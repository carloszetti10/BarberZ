using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Regras de negócio para cadastro e edição de usuários e seus perfis no estabelecimento.
/// </summary>
public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPerfilRepository _perfilRepository;
    private readonly IPermissaoService _permissaoService;
    private readonly IUsuarioLogado _usuarioLogado;
    private readonly PasswordHasher<object> _passwordHasher = new();

    public UsuarioService(
        IUsuarioRepository usuarioRepository,
        IPerfilRepository perfilRepository,
        IPermissaoService permissaoService,
        IUsuarioLogado usuarioLogado)
    {
        _usuarioRepository = usuarioRepository;
        _perfilRepository = perfilRepository;
        _permissaoService = permissaoService;
        _usuarioLogado = usuarioLogado;
    }

    public async Task<ResultadoPaginadoDto<UsuarioBarbeariaDto>> ListarPaginadoAsync(FiltroPaginadoDto filtro)
    {
        var empresaId = _usuarioLogado.EmpresaId;
        await _permissaoService.GarantirCatalogoEPerfisPadraoAsync(empresaId);

        filtro.Normalizar();
        var (itens, total) = await _usuarioRepository.ListarPaginadoPorEmpresaAsync(empresaId, filtro);

        return new ResultadoPaginadoDto<UsuarioBarbeariaDto>
        {
            Itens = itens.Select(ParaDto).ToList(),
            Pagina = filtro.Pagina,
            TamanhoPagina = filtro.TamanhoPagina,
            TotalItens = total
        };
    }

    public async Task<UsuarioBarbeariaDto> CriarAsync(CriarUsuarioBarbeariaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Email))
            throw AplicacaoExcecao.DadoInvalido("Nome e e-mail são obrigatórios.");

        var empresaId = _usuarioLogado.EmpresaId;
        await _permissaoService.GarantirCatalogoEPerfisPadraoAsync(empresaId);

        var perfis = await ValidarEObterPerfisParaAtribuicaoAsync(dto.PerfilIds, empresaId);

        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);

        if (usuario == null)
        {
            ValidarSenhaProvisoria(dto.SenhaProvisoria);

            usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = emailNormalizado,
                Telefone = dto.Telefone?.Trim(),
                HashSenha = _passwordHasher.HashPassword(new object(), dto.SenhaProvisoria),
                ExigeTrocaSenha = true,
                Ativo = true,
                CriadoEm = DateTime.UtcNow
            };

            await _usuarioRepository.AdicionarUsuarioAsync(usuario);
        }
        else
        {
            var jaVinculado = await _usuarioRepository.ExisteVinculoNaEmpresaAsync(usuario.Id, empresaId);
            if (jaVinculado)
                throw AplicacaoExcecao.Conflito("Este e-mail já está cadastrado neste estabelecimento.");
        }

        var vinculo = new UsuarioEmpresa
        {
            UsuarioId = usuario.Id,
            EmpresaId = empresaId,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };

        await _usuarioRepository.AdicionarVinculoAsync(vinculo);
        await _usuarioRepository.DefinirPerfisDoVinculoAsync(vinculo.Id, empresaId, perfis.Select(p => p.Id).ToList());

        var vinculoCompleto = await _usuarioRepository.ObterVinculoPorIdAsync(vinculo.Id, empresaId);
        return ParaDto(vinculoCompleto ?? vinculo);
    }

    public async Task<UsuarioBarbeariaDto> AtualizarAsync(long usuarioEmpresaId, AtualizarUsuarioBarbeariaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw AplicacaoExcecao.DadoInvalido("O nome é obrigatório.");

        var empresaId = _usuarioLogado.EmpresaId;
        var vinculo = await _usuarioRepository.ObterVinculoPorIdAsync(usuarioEmpresaId, empresaId);
        if (vinculo == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado neste estabelecimento.");

        var alterandoPropriosPerfis = dto.PerfilIds.Count > 0 && vinculo.UsuarioId == _usuarioLogado.UsuarioId;
        if (alterandoPropriosPerfis)
        {
            var atuais = vinculo.Perfis.Select(up => up.PerfilId).OrderBy(id => id).ToList();
            var novos = dto.PerfilIds.Distinct().OrderBy(id => id).ToList();
            if (!atuais.SequenceEqual(novos))
                throw new AplicacaoExcecao("Você não pode alterar os seus próprios perfis.", StatusCodes.Status403Forbidden);
        }

        List<Perfil>? perfisValidados = null;
        if (dto.PerfilIds.Count > 0 && vinculo.UsuarioId != _usuarioLogado.UsuarioId)
            perfisValidados = await ValidarEObterPerfisParaAtribuicaoAsync(dto.PerfilIds, empresaId);

        var eraProprietario = vinculo.Perfis.Any(up =>
            up.Perfil.Ativo && up.Perfil.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);

        var continuaraProprietario = perfisValidados != null
            ? perfisValidados.Any(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario)
            : eraProprietario;

        if (eraProprietario && (!dto.Ativo || !continuaraProprietario))
        {
            var outrosProprietarios = await _usuarioRepository.ContarProprietariosAtivosAsync(empresaId, vinculo.Id);
            if (outrosProprietarios == 0)
                throw AplicacaoExcecao.DadoInvalido("O estabelecimento precisa manter ao menos um proprietário ativo.");
        }

        vinculo.Usuario.Nome = dto.Nome.Trim();
        vinculo.Usuario.Telefone = dto.Telefone?.Trim();
        await _usuarioRepository.AtualizarAsync(vinculo.Usuario);

        var foiInativado = vinculo.Ativo && !dto.Ativo;
        vinculo.Ativo = dto.Ativo;
        await _usuarioRepository.AtualizarVinculoAsync(vinculo);

        if (perfisValidados != null)
        {
            await _usuarioRepository.DefinirPerfisDoVinculoAsync(
                vinculo.Id,
                empresaId,
                perfisValidados.Select(p => p.Id).ToList());
        }

        if (foiInativado)
            await _usuarioRepository.RevogarSessoesDoVinculoAsync(vinculo.UsuarioId, empresaId);

        _permissaoService.InvalidarCacheUsuario(empresaId, vinculo.UsuarioId);

        var atualizado = await _usuarioRepository.ObterVinculoPorIdAsync(vinculo.Id, empresaId);
        return ParaDto(atualizado ?? vinculo);
    }

    public async Task<UsuarioBarbeariaDto> DefinirPerfisAsync(long usuarioEmpresaId, DefinirPerfisUsuarioDto dto)
    {
        var empresaId = _usuarioLogado.EmpresaId;
        var vinculo = await _usuarioRepository.ObterVinculoPorIdAsync(usuarioEmpresaId, empresaId);
        if (vinculo == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado neste estabelecimento.");

        if (vinculo.UsuarioId == _usuarioLogado.UsuarioId)
            throw new AplicacaoExcecao("Você não pode alterar os seus próprios perfis.", StatusCodes.Status403Forbidden);

        var perfis = await ValidarEObterPerfisParaAtribuicaoAsync(dto.PerfilIds, empresaId);

        var eraProprietario = vinculo.Perfis.Any(up =>
            up.Perfil.Ativo && up.Perfil.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);
        var continuaraProprietario = perfis.Any(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);

        if (eraProprietario && !continuaraProprietario)
        {
            var outrosProprietarios = await _usuarioRepository.ContarProprietariosAtivosAsync(empresaId, vinculo.Id);
            if (outrosProprietarios == 0)
                throw AplicacaoExcecao.DadoInvalido("O estabelecimento precisa manter ao menos um proprietário ativo.");
        }

        await _usuarioRepository.DefinirPerfisDoVinculoAsync(
            vinculo.Id,
            empresaId,
            perfis.Select(p => p.Id).ToList());

        _permissaoService.InvalidarCacheUsuario(empresaId, vinculo.UsuarioId);

        var atualizado = await _usuarioRepository.ObterVinculoPorIdAsync(vinculo.Id, empresaId);
        return ParaDto(atualizado ?? vinculo);
    }

    private async Task<List<Perfil>> ValidarEObterPerfisParaAtribuicaoAsync(List<long> perfilIds, long empresaId)
    {
        var idsDistintos = perfilIds.Distinct().ToList();
        if (idsDistintos.Count == 0)
            throw AplicacaoExcecao.DadoInvalido("Selecione ao menos um perfil ativo para o usuário.");

        var perfis = await _perfilRepository.ObterPorIdsAsync(idsDistintos, empresaId);
        if (perfis.Count != idsDistintos.Count)
            throw AplicacaoExcecao.NaoEncontrado("Um ou mais perfis não foram encontrados para este estabelecimento.");

        if (perfis.Any(p => !p.Ativo))
            throw AplicacaoExcecao.DadoInvalido("Não é possível atribuir um perfil inativo.");

        var temProprietario = perfis.Any(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);
        if (temProprietario && perfis.Count > 1)
            throw AplicacaoExcecao.DadoInvalido("O perfil Proprietário já possui acesso total e não pode ser acumulado com outros perfis.");

        // Sem escalada de privilégio: quem atribui perfis precisa possuir todas as permissões do perfil atribuído.
        var permissoesAtuais = (await _permissaoService.ListarCodigosPermissoesEfetivasAsync(
            _usuarioLogado.UsuarioId, empresaId)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var perfil in perfis)
        {
            var codigosPerfil = perfil.Permissoes
                .Where(pp => pp.Permissao.Ativo)
                .Select(pp => pp.Permissao.Codigo);

            if (codigosPerfil.Any(c => !permissoesAtuais.Contains(c)))
            {
                throw new AplicacaoExcecao(
                    $"Você não pode atribuir o perfil '{perfil.Nome}' porque ele contém permissões que você não possui.",
                    StatusCodes.Status403Forbidden);
            }
        }

        return perfis;
    }

    private static void ValidarSenhaProvisoria(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 8)
            throw AplicacaoExcecao.DadoInvalido("A senha provisória deve ter no mínimo 8 caracteres.");

        if (!senha.Any(char.IsLetter) || !senha.Any(char.IsDigit))
            throw AplicacaoExcecao.DadoInvalido("A senha provisória deve conter letras e números.");
    }

    private static UsuarioBarbeariaDto ParaDto(UsuarioEmpresa vinculo) => new()
    {
        UsuarioEmpresaId = vinculo.Id,
        UsuarioId = vinculo.UsuarioId,
        Nome = vinculo.Usuario.Nome,
        Email = vinculo.Usuario.Email,
        Telefone = vinculo.Usuario.Telefone,
        Perfis = vinculo.Perfis
            .Where(up => up.Perfil != null)
            .Select(up => new UsuarioPerfilResumoDto
            {
                PerfilId = up.PerfilId,
                Nome = up.Perfil.Nome,
                Codigo = up.Perfil.Codigo
            })
            .OrderBy(p => p.Nome)
            .ToList(),
        Ativo = vinculo.Ativo,
        ExigeTrocaSenha = vinculo.Usuario.ExigeTrocaSenha,
        CriadoEm = vinculo.CriadoEm
    };
}
