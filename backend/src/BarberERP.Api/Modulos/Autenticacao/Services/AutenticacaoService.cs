using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Modulos.Autenticacao.Dtos;
using BarberERP.Api.Modulos.Autenticacao.Models;
using BarberERP.Api.Modulos.Autenticacao.Repositories;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace BarberERP.Api.Modulos.Autenticacao.Services;

/// <summary>
/// Regras de negócio da autenticação: login, seleção de barbearia, bloqueio por tentativas,
/// troca de senha e controle de sessões.
/// </summary>
public class AutenticacaoService : IAutenticacaoService
{
    private const string MensagemCredenciaisInvalidas = "E-mail ou senha inválidos.";
    private static readonly string HashDummyTempoConstante =
        new PasswordHasher<object>().HashPassword(new object(), "SenhaDummyParaTempoConstante123!");

    private readonly ISessaoRepository _sessaoRepository;
    private readonly IRastroSegurancaRepository _rastroRepository;
    private readonly IProvedorIdentidadeAutenticacao _identidade;
    private readonly IUsuarioLogado _usuarioLogado;
    private readonly OpcoesAutenticacao _opcoes;
    private readonly IPermissaoService? _permissaoService;
    private readonly PasswordHasher<object> _passwordHasher = new();

    public AutenticacaoService(
        ISessaoRepository sessaoRepository,
        IRastroSegurancaRepository rastroRepository,
        IProvedorIdentidadeAutenticacao identidade,
        IUsuarioLogado usuarioLogado,
        IOptions<OpcoesAutenticacao> opcoes,
        IPermissaoService? permissaoService = null)
    {
        _sessaoRepository = sessaoRepository;
        _rastroRepository = rastroRepository;
        _identidade = identidade;
        _usuarioLogado = usuarioLogado;
        _opcoes = opcoes.Value;
        _permissaoService = permissaoService;
    }

    public async Task<(RespostaLoginDto Resposta, string? TokenBrutoSessao)> EntrarAsync(
        RequisicaoLoginDto dadosLogin,
        string enderecoIp,
        string? agenteUsuario)
    {
        if (string.IsNullOrWhiteSpace(dadosLogin.Email) || string.IsNullOrWhiteSpace(dadosLogin.Senha))
            throw AplicacaoExcecao.DadoInvalido("E-mail e senha são obrigatórios.");

        var agora = DateTime.UtcNow;
        var hashEmail = GeradorTokenSessao.CalcularHashEmail(dadosLogin.Email);

        // 1. Proteção contra ataques por IP e por e-mail.
        await VerificarLimitesDeTentativasAsync(hashEmail, enderecoIp, agora);

        // 2. Busca o usuário e valida a senha.
        // Quando o e-mail não existe, executa uma verificação dummy para equalizar o tempo de resposta.
        var usuario = await _identidade.BuscarUsuarioPorEmailAsync(dadosLogin.Email.Trim());
        var senhaValida = usuario != null
            ? SenhaConfere(usuario.HashSenha, dadosLogin.Senha)
            : SenhaConfere(HashDummyTempoConstante, dadosLogin.Senha) && false;

        if (usuario == null || !usuario.Ativo || !senhaValida)
        {
            var motivo = usuario == null ? "EmailInexistente" : (!usuario.Ativo ? "UsuarioInativo" : "SenhaIncorreta");
            await RegistrarTentativaAsync(hashEmail, enderecoIp, sucesso: false, motivo, agora);
            await RegistrarEventoAsync(usuario?.UsuarioId, null, "LoginFalha", motivo, enderecoIp, agora);

            throw new AplicacaoExcecao(MensagemCredenciaisInvalidas, StatusCodes.Status401Unauthorized);
        }

        await RegistrarTentativaAsync(hashEmail, enderecoIp, sucesso: true, motivoFalha: null, agora);

        // 3. Se for AdmSistema (administrador da plataforma), cria sessão global sem exigir barbearia vinculada.
        if (usuario.EhAdmSistema)
        {
            return await CriarSessaoLoginAsync(
                usuario,
                empresaId: null,
                nomeEmpresa: "Administração do Sistema",
                papel: ConstantesAutenticacao.Papeis.AdmSistema,
                perfis: new List<string> { "Administrador do Sistema" },
                manterConectado: dadosLogin.ManterConectado,
                enderecoIp,
                agenteUsuario,
                agora);
        }

        // 4. Verifica em quais estabelecimentos ativos o usuário tem acesso.
        var barbearias = await _identidade.ListarBarbeariasAtivasDoUsuarioAsync(usuario.UsuarioId);
        if (barbearias.Count == 0)
        {
            await RegistrarEventoAsync(usuario.UsuarioId, null, "LoginFalha", "SemBarbeariaAtiva", enderecoIp, agora);
            throw new AplicacaoExcecao("Usuário não possui estabelecimento ativo vinculado.", StatusCodes.Status403Forbidden);
        }

        // 5. Se tem mais de um estabelecimento e ainda não escolheu, devolve a lista para escolha.
        if (barbearias.Count > 1 && dadosLogin.EmpresaId == null)
        {
            var respostaSelecao = new RespostaLoginDto
            {
                LoginConcluido = false,
                RequerSelecaoEmpresa = true,
                EmpresasDisponiveis = barbearias.Select(b => new EmpresaDisponivelLoginDto
                {
                    EmpresaId = b.EmpresaId,
                    NomeEmpresa = b.NomeEmpresa,
                    Papel = b.Papel,
                    Perfis = b.Perfis
                }).ToList()
            };

            return (respostaSelecao, null);
        }

        // 6. Define o estabelecimento escolhido (ou o único disponível) e valida o vínculo.
        var barbeariaEscolhida = SelecionarBarbearia(barbearias, dadosLogin.EmpresaId);

        return await CriarSessaoLoginAsync(
            usuario,
            barbeariaEscolhida.EmpresaId,
            barbeariaEscolhida.NomeEmpresa,
            barbeariaEscolhida.Papel,
            barbeariaEscolhida.Perfis,
            dadosLogin.ManterConectado,
            enderecoIp,
            agenteUsuario,
            agora,
            barbeariaEscolhida.CorPrimaria);
    }

    private async Task<(RespostaLoginDto Resposta, string? TokenBrutoSessao)> CriarSessaoLoginAsync(
        UsuarioCredenciaisDto usuario,
        long? empresaId,
        string nomeEmpresa,
        string papel,
        List<string> perfis,
        bool manterConectado,
        string enderecoIp,
        string? agenteUsuario,
        DateTime agora,
        string? corPrimaria = null)
    {
        var (tokenBruto, hashToken) = GeradorTokenSessao.Gerar();
        var duracaoDias = manterConectado ? _opcoes.SessaoDuracaoMaximaDias : 1;

        var ehAdmSistema = papel == ConstantesAutenticacao.Papeis.AdmSistema;

        var novaSessao = new Sessao
        {
            UsuarioId = ehAdmSistema ? null : usuario.UsuarioId,
            AdministradorSistemaId = ehAdmSistema ? usuario.UsuarioId : null,
            EmpresaId = empresaId,
            Papel = papel,
            HashToken = hashToken,
            EnderecoIp = enderecoIp,
            AgenteUsuario = agenteUsuario,
            CriadoEm = agora,
            UltimoAcessoEm = agora,
            ExpiraEm = agora.AddDays(duracaoDias)
        };

        await _sessaoRepository.AdicionarAsync(novaSessao);
        await RegistrarEventoAsync(usuario.UsuarioId, empresaId, "LoginSucesso", "Login realizado", enderecoIp, agora);

        var permissoes = (!ehAdmSistema && empresaId != null && _permissaoService != null)
            ? await _permissaoService.ListarCodigosPermissoesEfetivasAsync(usuario.UsuarioId, empresaId.Value)
            : new List<string>();

        var resposta = new RespostaLoginDto
        {
            LoginConcluido = true,
            RequerSelecaoEmpresa = false,
            Usuario = new UsuarioAutenticadoDto
            {
                UsuarioId = usuario.UsuarioId,
                NomeUsuario = usuario.Nome,
                Email = usuario.Email,
                EmpresaId = empresaId,
                NomeEmpresa = nomeEmpresa,
                CorPrimaria = corPrimaria,
                Papel = papel,
                EhAdmSistema = ehAdmSistema,
                ExigeTrocaSenha = usuario.ExigeTrocaSenha,
                Perfis = perfis,
                Permissoes = permissoes
            }
        };

        return (resposta, tokenBruto);
    }

    public async Task SairAsync(string enderecoIp)
    {
        if (_usuarioLogado.SessaoId == null)
            return;

        var agora = DateTime.UtcNow;
        var sessao = await _sessaoRepository.ObterPorIdAsync(_usuarioLogado.SessaoId.Value);

        if (sessao != null && sessao.RevogadaEm == null)
        {
            sessao.RevogadaEm = agora;
            await _sessaoRepository.AtualizarAsync(sessao);
        }

        await RegistrarEventoAsync(_usuarioLogado.UsuarioId, ObterEmpresaIdOpcional(), "Logout", "Logout manual", enderecoIp, agora);
    }

    public async Task<UsuarioAutenticadoDto> ObterUsuarioAtualAsync()
    {
        var ehAdmSistema = EhAdmSistemaAtual();
        var usuario = await _identidade.BuscarUsuarioPorIdAsync(_usuarioLogado.UsuarioId, ehAdmSistema);
        if (usuario == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado.");

        var empresaIdAtiva = ObterEmpresaIdOpcional();
        var nomeEmpresa = "Administração do Sistema";
        string? corPrimaria = null;
        var perfis = ehAdmSistema
            ? new List<string> { "Administrador do Sistema" }
            : new List<string>();

        if (empresaIdAtiva != null)
        {
            var barbearias = await _identidade.ListarBarbeariasAtivasDoUsuarioAsync(usuario.UsuarioId);
            var vinculoAtivo = barbearias.FirstOrDefault(b => b.EmpresaId == empresaIdAtiva.Value);
            nomeEmpresa = vinculoAtivo?.NomeEmpresa ?? string.Empty;
            corPrimaria = vinculoAtivo?.CorPrimaria;
            if (vinculoAtivo != null)
                perfis = vinculoAtivo.Perfis;
        }

        var permissoes = (!ehAdmSistema && empresaIdAtiva != null && _permissaoService != null)
            ? await _permissaoService.ListarCodigosPermissoesEfetivasAsync(usuario.UsuarioId, empresaIdAtiva.Value)
            : new List<string>();

        return new UsuarioAutenticadoDto
        {
            UsuarioId = usuario.UsuarioId,
            NomeUsuario = usuario.Nome,
            Email = usuario.Email,
            EmpresaId = empresaIdAtiva,
            NomeEmpresa = nomeEmpresa,
            CorPrimaria = corPrimaria,
            Papel = _usuarioLogado.Papel,
            EhAdmSistema = ehAdmSistema,
            ExigeTrocaSenha = usuario.ExigeTrocaSenha,
            Perfis = perfis,
            Permissoes = permissoes
        };
    }

    public async Task TrocarSenhaAsync(TrocarSenhaDto dadosTrocaSenha, string enderecoIp)
    {
        if (dadosTrocaSenha.NovaSenha != dadosTrocaSenha.ConfirmacaoNovaSenha)
            throw AplicacaoExcecao.DadoInvalido("A confirmação da nova senha não confere.");

        ValidarForcaSenha(dadosTrocaSenha.NovaSenha);

        var ehAdmSistema = EhAdmSistemaAtual();
        var usuario = await _identidade.BuscarUsuarioPorIdAsync(_usuarioLogado.UsuarioId, ehAdmSistema);
        if (usuario == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado.");

        if (!SenhaConfere(usuario.HashSenha, dadosTrocaSenha.SenhaAtual))
            throw AplicacaoExcecao.DadoInvalido("A senha atual está incorreta.");

        var novoHash = _passwordHasher.HashPassword(new object(), dadosTrocaSenha.NovaSenha);
        await _identidade.AtualizarHashSenhaAsync(usuario.UsuarioId, novoHash, ehAdmSistema);

        // Por segurança, encerra todas as outras sessões ativas e mantém apenas a atual.
        var agora = DateTime.UtcNow;
        await _sessaoRepository.RevogarSessoesDoUsuarioAsync(usuario.UsuarioId, agora, _usuarioLogado.SessaoId, ehAdmSistema);
        await RegistrarEventoAsync(usuario.UsuarioId, ObterEmpresaIdOpcional(), "SenhaTrocada", "Outras sessões encerradas", enderecoIp, agora);
    }

    public async Task<List<SessaoAtivaDto>> ListarSessoesAtivasAsync()
    {
        var agora = DateTime.UtcNow;
        var sessoes = await _sessaoRepository.ListarSessoesAtivasDoUsuarioAsync(_usuarioLogado.UsuarioId, agora, EhAdmSistemaAtual());

        var resultado = new List<SessaoAtivaDto>();

        foreach (var sessao in sessoes)
        {
            // Filtra também sessões que já passaram do limite de inatividade.
            if (sessao.UltimoAcessoEm.AddDays(_opcoes.SessaoInatividadeDias) <= agora)
                continue;

            resultado.Add(new SessaoAtivaDto
            {
                SessaoId = sessao.Id,
                EnderecoIp = sessao.EnderecoIp,
                AgenteUsuario = sessao.AgenteUsuario,
                CriadoEm = sessao.CriadoEm,
                UltimoAcessoEm = sessao.UltimoAcessoEm,
                ExpiraEm = sessao.ExpiraEm,
                SessaoAtual = _usuarioLogado.SessaoId == sessao.Id
            });
        }

        return resultado;
    }

    public async Task EncerrarSessaoAsync(long sessaoId, string enderecoIp)
    {
        var sessao = await _sessaoRepository.ObterPorIdAsync(sessaoId);
        var donoSessao = sessao != null && (EhAdmSistemaAtual()
            ? sessao.AdministradorSistemaId == _usuarioLogado.UsuarioId
            : sessao.UsuarioId == _usuarioLogado.UsuarioId);

        // Garante que um usuário nunca consiga encerrar a sessão de outro usuário.
        if (!donoSessao)
            throw AplicacaoExcecao.NaoEncontrado("Sessão não encontrada.");

        if (sessao!.RevogadaEm == null)
        {
            var agora = DateTime.UtcNow;
            sessao.RevogadaEm = agora;
            await _sessaoRepository.AtualizarAsync(sessao);
            await RegistrarEventoAsync(_usuarioLogado.UsuarioId, ObterEmpresaIdOpcional(), "SessaoRevogada", $"Sessão {sessaoId} encerrada", enderecoIp, agora);
        }
    }

    public async Task EncerrarTodasSessoesAsync(string enderecoIp)
    {
        var agora = DateTime.UtcNow;
        await _sessaoRepository.RevogarSessoesDoUsuarioAsync(_usuarioLogado.UsuarioId, agora, sessaoIdParaManter: null, EhAdmSistemaAtual());
        await RegistrarEventoAsync(_usuarioLogado.UsuarioId, ObterEmpresaIdOpcional(), "LogoutTodasSessoes", "Todas as sessões encerradas", enderecoIp, agora);
    }

    private bool EhAdmSistemaAtual() =>
        _usuarioLogado.Papel == ConstantesAutenticacao.Papeis.AdmSistema;

    private long? ObterEmpresaIdOpcional() =>
        EhAdmSistemaAtual() ? null : _usuarioLogado.EmpresaId;

    private async Task VerificarLimitesDeTentativasAsync(string hashEmail, string enderecoIp, DateTime agora)
    {
        var inicioJanelaIp = agora.AddMinutes(-1);
        var tentativasIp = await _rastroRepository.ContarTentativasRecentesPorIpAsync(enderecoIp, inicioJanelaIp);

        if (tentativasIp >= _opcoes.LimiteTentativasPorIpPorMinuto)
            throw new AplicacaoExcecao("Muitas tentativas de login. Aguarde um minuto e tente novamente.", StatusCodes.Status429TooManyRequests);

        var inicioJanelaEmail = agora.AddMinutes(-_opcoes.JanelaFalhasEmailMinutos);
        var falhasEmail = await _rastroRepository.ContarFalhasRecentesPorEmailAsync(hashEmail, inicioJanelaEmail);

        if (falhasEmail >= _opcoes.LimiteFalhasPorEmail)
            throw new AplicacaoExcecao("Muitas tentativas inválidas. Aguarde alguns minutos e tente novamente.", StatusCodes.Status429TooManyRequests);
    }

    private static VinculoBarbeariaDto SelecionarBarbearia(List<VinculoBarbeariaDto> barbearias, long? empresaId)
    {
        if (empresaId == null)
            return barbearias[0];

        var barbearia = barbearias.FirstOrDefault(b => b.EmpresaId == empresaId.Value);
        if (barbearia == null)
            throw new AplicacaoExcecao("Você não tem acesso à barbearia informada.", StatusCodes.Status403Forbidden);

        return barbearia;
    }

    private bool SenhaConfere(string hashSalvo, string senhaInformada)
    {
        var resultado = _passwordHasher.VerifyHashedPassword(new object(), hashSalvo, senhaInformada);
        return resultado == PasswordVerificationResult.Success
            || resultado == PasswordVerificationResult.SuccessRehashNeeded;
    }

    private static void ValidarForcaSenha(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 8)
            throw AplicacaoExcecao.DadoInvalido("A senha deve ter no mínimo 8 caracteres.");

        var temLetra = senha.Any(char.IsLetter);
        var temNumero = senha.Any(char.IsDigit);

        if (!temLetra || !temNumero)
            throw AplicacaoExcecao.DadoInvalido("A senha deve conter letras e números.");
    }

    private async Task RegistrarTentativaAsync(string hashEmail, string enderecoIp, bool sucesso, string? motivoFalha, DateTime agora)
    {
        await _rastroRepository.RegistrarTentativaLoginAsync(new TentativaLogin
        {
            HashEmail = hashEmail,
            EnderecoIp = enderecoIp,
            Sucesso = sucesso,
            MotivoFalha = motivoFalha,
            TentadoEm = agora
        });
    }

    private async Task RegistrarEventoAsync(long? usuarioId, long? empresaId, string tipoEvento, string detalhes, string enderecoIp, DateTime agora)
    {
        await _rastroRepository.RegistrarEventoSegurancaAsync(new EventoSeguranca
        {
            UsuarioId = usuarioId,
            EmpresaId = empresaId,
            TipoEvento = tipoEvento,
            Detalhes = detalhes,
            EnderecoIp = enderecoIp,
            CriadoEm = agora
        });
    }
}
