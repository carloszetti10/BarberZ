using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Autorizacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Avalia permissões efetivas (Proprietário -> Exceção Negada -> Exceção Concedida -> União dos Perfis)
/// e gerencia exceções individuais por vínculo com cache em memória.
/// </summary>
public class PermissaoService : IPermissaoService
{
    private static readonly TimeSpan DuracaoCache = TimeSpan.FromMinutes(5);

    private readonly IPermissaoRepository _permissaoRepository;
    private readonly IPerfilRepository _perfilRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUsuarioLogado _usuarioLogado;
    private readonly IMemoryCache _cache;

    public PermissaoService(
        IPermissaoRepository permissaoRepository,
        IPerfilRepository perfilRepository,
        IUsuarioRepository usuarioRepository,
        IUsuarioLogado usuarioLogado,
        IMemoryCache cache)
    {
        _permissaoRepository = permissaoRepository;
        _perfilRepository = perfilRepository;
        _usuarioRepository = usuarioRepository;
        _usuarioLogado = usuarioLogado;
        _cache = cache;
    }

    public async Task GarantirCatalogoEPerfisPadraoAsync(long empresaId)
    {
        await SincronizarCatalogoAsync();

        var existentes = await _perfilRepository.ListarTodosDaEmpresaAsync(empresaId);
        if (existentes.Count > 0)
            return;

        var catalogo = await _permissaoRepository.ListarPermissoesAtivasAsync();

        var perfilProprietario = await _perfilRepository.AdicionarAsync(new Perfil
        {
            EmpresaId = empresaId,
            Nome = "Proprietário",
            Descricao = "Acesso completo ao estabelecimento",
            Codigo = ConstantesAutenticacao.CodigosPerfil.Proprietario,
            Sistema = true,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        });

        await _perfilRepository.AtualizarPermissoesDoPerfilAsync(
            perfilProprietario.Id,
            empresaId,
            catalogo.Select(p => p.Id).ToList());

        var perfilColaborador = await _perfilRepository.AdicionarAsync(new Perfil
        {
            EmpresaId = empresaId,
            Nome = "Colaborador",
            Descricao = "Perfil padrão de colaboradores do estabelecimento",
            Codigo = ConstantesAutenticacao.CodigosPerfil.Colaborador,
            Sistema = true,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        });

        var idsColaborador = catalogo
            .Where(p => CatalogoPermissoes.PadraoColaborador.Contains(p.Codigo))
            .Select(p => p.Id)
            .ToList();

        await _perfilRepository.AtualizarPermissoesDoPerfilAsync(
            perfilColaborador.Id,
            empresaId,
            idsColaborador);
    }

    public async Task<List<PermissaoSistemaDto>> ListarCatalogoAsync()
    {
        await SincronizarCatalogoAsync();
        var lista = await _permissaoRepository.ListarPermissoesAtivasAsync();

        return lista.Select(p => new PermissaoSistemaDto
        {
            Id = p.Id,
            Codigo = p.Codigo,
            Nome = p.Nome,
            Modulo = p.Modulo,
            Descricao = p.Descricao
        }).ToList();
    }

    public async Task<List<PermissaoEfetivaUsuarioDto>> ListarPermissoesDoUsuarioAsync(long usuarioEmpresaId)
    {
        await SincronizarCatalogoAsync();

        var vinculo = await _usuarioRepository.ObterVinculoPorIdAsync(usuarioEmpresaId, _usuarioLogado.EmpresaId);
        if (vinculo == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado neste estabelecimento.");

        return await CalcularPermissoesEfetivasAsync(vinculo);
    }

    public async Task<List<string>> ListarCodigosPermissoesEfetivasAsync(long usuarioId, long empresaId)
    {
        var chave = ObterChaveCache(empresaId, usuarioId);
        if (_cache.TryGetValue<HashSet<string>>(chave, out var cached) && cached != null)
            return cached.OrderBy(c => c).ToList();

        var vinculo = await _usuarioRepository.ObterVinculoAtivoAsync(usuarioId, empresaId);
        if (vinculo == null)
            return new List<string>();

        var efetivas = await CalcularPermissoesEfetivasAsync(vinculo);
        var conjunto = efetivas
            .Where(e => e.Concedida)
            .Select(e => e.Codigo)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        _cache.Set(chave, conjunto, DuracaoCache);
        return conjunto.OrderBy(c => c).ToList();
    }

    public async Task SalvarExcecoesDoUsuarioAsync(long usuarioEmpresaId, SalvarExcecoesUsuarioDto dto)
    {
        await SincronizarCatalogoAsync();

        var empresaId = _usuarioLogado.EmpresaId;
        var vinculo = await _usuarioRepository.ObterVinculoPorIdAsync(usuarioEmpresaId, empresaId);
        if (vinculo == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado neste estabelecimento.");

        if (vinculo.UsuarioId == _usuarioLogado.UsuarioId)
            throw new AplicacaoExcecao("Você não pode alterar suas próprias exceções de permissão.", StatusCodes.Status403Forbidden);

        var ehProprietarioAlvo = vinculo.Perfis.Any(up =>
            up.Perfil.Ativo && up.Perfil.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);

        if (ehProprietarioAlvo)
            throw AplicacaoExcecao.DadoInvalido("Exceções individuais não se aplicam ao perfil Proprietário.");

        var catalogo = await _permissaoRepository.ListarPermissoesAtivasAsync();
        var porCodigo = catalogo.ToDictionary(p => p.Codigo, StringComparer.OrdinalIgnoreCase);

        // Sem escalada de privilégio: quem concede exceção só pode conceder o que ele mesmo possui.
        var permissoesAtuais = (await ListarCodigosPermissoesEfetivasAsync(_usuarioLogado.UsuarioId, empresaId))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var excecoesParaSalvar = new List<(long PermissaoId, bool Concedida, string? Motivo)>();
        foreach (var item in dto.Excecoes.Where(e => e.Concedida.HasValue))
        {
            if (!porCodigo.TryGetValue(item.CodigoPermissao, out var permissao))
                throw AplicacaoExcecao.DadoInvalido($"Permissão '{item.CodigoPermissao}' inválida.");

            if (item.Concedida == true && !permissoesAtuais.Contains(permissao.Codigo))
                throw new AplicacaoExcecao(
                    $"Você não pode conceder a permissão '{permissao.Codigo}' porque não a possui.",
                    StatusCodes.Status403Forbidden);

            excecoesParaSalvar.Add((permissao.Id, item.Concedida!.Value, item.Motivo?.Trim()));
        }

        await _permissaoRepository.SalvarExcecoesDoUsuarioAsync(vinculo.Id, empresaId, excecoesParaSalvar);
        InvalidarCacheUsuario(empresaId, vinculo.UsuarioId);
    }

    public async Task<bool> UsuarioAtualTemPermissaoAsync(string codigoPermissao)
    {
        if (!_usuarioLogado.EstaAutenticado)
            return false;

        if (_usuarioLogado.Papel == ConstantesAutenticacao.Papeis.AdmSistema)
            return false;

        var chave = ObterChaveCache(_usuarioLogado.EmpresaId, _usuarioLogado.UsuarioId);
        if (_cache.TryGetValue<HashSet<string>>(chave, out var cached) && cached != null)
            return cached.Contains(codigoPermissao);

        var codigos = await ListarCodigosPermissoesEfetivasAsync(_usuarioLogado.UsuarioId, _usuarioLogado.EmpresaId);
        return codigos.Contains(codigoPermissao, StringComparer.OrdinalIgnoreCase);
    }

    public async Task ExigirPermissaoAsync(string codigoPermissao)
    {
        var permitido = await UsuarioAtualTemPermissaoAsync(codigoPermissao);
        if (!permitido)
            throw new AplicacaoExcecao("Você não tem permissão para executar esta operação.", StatusCodes.Status403Forbidden);
    }

    public void InvalidarCacheUsuario(long empresaId, long usuarioId)
    {
        _cache.Remove(ObterChaveCache(empresaId, usuarioId));
    }

    public void InvalidarCacheEmpresa(long empresaId)
    {
        var chaveVersao = ObterChaveVersaoEmpresa(empresaId);
        var versaoAtual = _cache.Get<long>(chaveVersao);
        _cache.Set(chaveVersao, versaoAtual + 1, TimeSpan.FromDays(1));
    }

    private async Task<List<PermissaoEfetivaUsuarioDto>> CalcularPermissoesEfetivasAsync(UsuarioEmpresa vinculo)
    {
        await SincronizarCatalogoAsync();
        var catalogo = await _permissaoRepository.ListarPermissoesAtivasAsync();

        var perfisAtivos = vinculo.Perfis
            .Where(up => up.Perfil.Ativo)
            .Select(up => up.Perfil)
            .ToList();

        var ehProprietario = perfisAtivos.Any(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);
        var codigosPorPerfil = await _perfilRepository.ListarCodigosPermissoesPorPerfisAsync(
            perfisAtivos.Select(p => p.Id),
            vinculo.EmpresaId);

        var excecoes = await _permissaoRepository.ListarExcecoesDoUsuarioAsync(vinculo.Id, vinculo.EmpresaId);
        var excecaoPorPermissaoId = excecoes.ToDictionary(e => e.PermissaoId);

        var resultado = new List<PermissaoEfetivaUsuarioDto>(catalogo.Count);

        foreach (var perm in catalogo)
        {
            var perfisQueConcedem = perfisAtivos
                .Where(p => codigosPorPerfil.TryGetValue(p.Id, out var cods) && cods.Contains(perm.Codigo))
                .Select(p => p.Nome)
                .ToList();

            excecaoPorPermissaoId.TryGetValue(perm.Id, out var excecao);

            bool concedida;
            string origem;

            if (ehProprietario)
            {
                // Regra 2: Proprietário tem acesso total; exceções são ignoradas.
                concedida = true;
                origem = "Proprietario";
            }
            else if (excecao is { Concedida: false })
            {
                // Regra 3: Exceção negada vence todos os perfis.
                concedida = false;
                origem = "ExcecaoNegada";
            }
            else if (excecao is { Concedida: true })
            {
                // Regra 4: Exceção concedida libera além dos perfis.
                concedida = true;
                origem = "ExcecaoConcedida";
            }
            else if (perfisQueConcedem.Count > 0)
            {
                // Regra 5: União das permissões dos perfis ativos.
                concedida = true;
                origem = "Perfil";
            }
            else
            {
                // Regra 6: Negar por padrão.
                concedida = false;
                origem = "Negada";
            }

            resultado.Add(new PermissaoEfetivaUsuarioDto
            {
                PermissaoId = perm.Id,
                Codigo = perm.Codigo,
                Nome = perm.Nome,
                Modulo = perm.Modulo,
                Descricao = perm.Descricao,
                Concedida = concedida,
                Origem = origem,
                Perfis = perfisQueConcedem,
                ExcecaoIndividual = ehProprietario ? null : excecao?.Concedida,
                Motivo = ehProprietario ? null : excecao?.Motivo
            });
        }

        return resultado;
    }

    private async Task SincronizarCatalogoAsync()
    {
        var definicoes = CatalogoPermissoes.Todas
            .Select(d => new Permissao
            {
                Codigo = d.Codigo,
                Nome = d.Nome,
                Modulo = d.Modulo,
                Descricao = d.Descricao,
                Ativo = true
            });

        await _permissaoRepository.SincronizarCatalogoPermissoesAsync(definicoes);
    }

    private string ObterChaveVersaoEmpresa(long empresaId) => $"perm:ver:{empresaId}";

    private string ObterChaveCache(long empresaId, long usuarioId)
    {
        var versao = _cache.Get<long>(ObterChaveVersaoEmpresa(empresaId));
        return $"perm:eff:{empresaId}:{versao}:{usuarioId}";
    }
}
