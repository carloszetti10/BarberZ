using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using Microsoft.AspNetCore.Http;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Gerencia os grupos padrão (Proprietario e Barbeiro), suas permissões e exceções individuais.
/// </summary>
public class PermissaoService : IPermissaoService
{
    private readonly IPermissaoRepository _permissaoRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUsuarioLogado _usuarioLogado;

    public PermissaoService(
        IPermissaoRepository permissaoRepository,
        IUsuarioRepository usuarioRepository,
        IUsuarioLogado usuarioLogado)
    {
        _permissaoRepository = permissaoRepository;
        _usuarioRepository = usuarioRepository;
        _usuarioLogado = usuarioLogado;
    }

    public async Task<List<PermissaoSistemaDto>> ListarCatalogoAsync()
    {
        await ExigirAlgumaPermissaoAsync("permissoes.gerenciar", "usuarios.gerenciar");
        await GarantirCatalogoNoBancoAsync();
        var lista = await _permissaoRepository.ListarTodasPermissoesAsync();

        return lista.Select(p => new PermissaoSistemaDto
        {
            Id = p.Id,
            Codigo = p.Codigo,
            Nome = p.Nome,
            Modulo = p.Modulo
        }).ToList();
    }

    public async Task<List<GrupoPermissaoDto>> ListarGruposDaEmpresaAsync()
    {
        await ExigirAlgumaPermissaoAsync("permissoes.gerenciar", "usuarios.gerenciar");

        var empresaId = _usuarioLogado.EmpresaId;
        await GarantirCatalogoNoBancoAsync();
        await GarantirGruposPadraoAsync(empresaId);

        var grupos = await _permissaoRepository.ListarGruposDaEmpresaAsync(empresaId);
        var resultado = new List<GrupoPermissaoDto>();

        foreach (var grupo in grupos)
        {
            var ids = await _permissaoRepository.ListarPermissaoIdsDoGrupoAsync(grupo.Id);
            resultado.Add(new GrupoPermissaoDto
            {
                Id = grupo.Id,
                Nome = grupo.Nome,
                PermissaoIds = ids
            });
        }

        return resultado;
    }

    public async Task AtualizarPermissoesDoGrupoAsync(long grupoId, AtualizarPermissoesGrupoDto dto)
    {
        await ExigirPermissaoAsync("permissoes.gerenciar");

        var grupo = await _permissaoRepository.ObterGrupoPorIdAsync(grupoId, _usuarioLogado.EmpresaId);
        if (grupo == null)
            throw AplicacaoExcecao.NaoEncontrado("Grupo de permissões não encontrado.");

        await ValidarPermissoesExistentesAsync(dto.PermissaoIds);

        await _permissaoRepository.AtualizarPermissoesDoGrupoAsync(grupo.Id, dto.PermissaoIds);
    }

    public async Task<List<PermissaoEfetivaUsuarioDto>> ListarPermissoesDoUsuarioAsync(long usuarioEmpresaId)
    {
        await ExigirPermissaoAsync("permissoes.gerenciar");
        await GarantirCatalogoNoBancoAsync();

        var vinculo = await _usuarioRepository.ObterVinculoPorIdAsync(usuarioEmpresaId, _usuarioLogado.EmpresaId);
        if (vinculo == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado nesta barbearia.");

        var catalogo = await _permissaoRepository.ListarTodasPermissoesAsync();
        var idsDoGrupo = vinculo.GrupoId != null
            ? await _permissaoRepository.ListarPermissaoIdsDoGrupoAsync(vinculo.GrupoId.Value)
            : new List<long>();

        var excecoes = await _permissaoRepository.ListarExcecoesDoUsuarioAsync(vinculo.Id);

        return catalogo.Select(p =>
        {
            var excecao = excecoes.FirstOrDefault(e => e.PermissaoId == p.Id);
            return new PermissaoEfetivaUsuarioDto
            {
                PermissaoId = p.Id,
                Codigo = p.Codigo,
                Nome = p.Nome,
                Modulo = p.Modulo,
                PermitidoNoGrupo = idsDoGrupo.Contains(p.Id),
                ExcecaoIndividual = excecao?.Permitido
            };
        }).ToList();
    }

    public async Task SalvarExcecoesDoUsuarioAsync(long usuarioEmpresaId, SalvarExcecoesUsuarioDto dto)
    {
        await ExigirPermissaoAsync("permissoes.gerenciar");

        var vinculo = await _usuarioRepository.ObterVinculoPorIdAsync(usuarioEmpresaId, _usuarioLogado.EmpresaId);
        if (vinculo == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado nesta barbearia.");

        // Mantém apenas os itens em que foi definida uma exceção explícita (true ou false).
        var excecoesParaSalvar = dto.Excecoes
            .Where(e => e.Permitido.HasValue)
            .Select(e => (e.PermissaoId, e.Permitido!.Value))
            .ToList();

        await ValidarPermissoesExistentesAsync(excecoesParaSalvar.Select(e => e.PermissaoId));

        await _permissaoRepository.SalvarExcecoesDoUsuarioAsync(vinculo.Id, excecoesParaSalvar);
    }

    public async Task<bool> UsuarioAtualTemPermissaoAsync(string codigoPermissao)
    {
        if (_usuarioLogado.Papel == ConstantesAutenticacao.Papeis.Proprietario)
            return true;

        if (_usuarioLogado.Papel == ConstantesAutenticacao.Papeis.AdmSistema)
            return false;

        var vinculo = await _usuarioRepository.ObterVinculoAtivoAsync(_usuarioLogado.UsuarioId, _usuarioLogado.EmpresaId);
        if (vinculo == null)
            return false;

        var catalogo = await _permissaoRepository.ListarTodasPermissoesAsync();
        var permissao = catalogo.FirstOrDefault(p => p.Codigo == codigoPermissao);
        if (permissao == null)
            return false;

        // 1. Exceção individual tem prioridade sobre o grupo.
        var excecoes = await _permissaoRepository.ListarExcecoesDoUsuarioAsync(vinculo.Id);
        var excecao = excecoes.FirstOrDefault(e => e.PermissaoId == permissao.Id);
        if (excecao != null)
            return excecao.Permitido;

        // 2. Sem exceção individual, segue o grupo do usuário.
        if (vinculo.GrupoId == null)
            return false;

        var idsGrupo = await _permissaoRepository.ListarPermissaoIdsDoGrupoAsync(vinculo.GrupoId.Value);
        return idsGrupo.Contains(permissao.Id);
    }

    public async Task ExigirPermissaoAsync(string codigoPermissao)
    {
        var permitido = await UsuarioAtualTemPermissaoAsync(codigoPermissao);
        if (!permitido)
            throw new AplicacaoExcecao("Você não tem permissão para executar esta operação.", StatusCodes.Status403Forbidden);
    }

    private async Task ExigirAlgumaPermissaoAsync(params string[] codigosPermissao)
    {
        foreach (var codigo in codigosPermissao)
        {
            if (await UsuarioAtualTemPermissaoAsync(codigo))
                return;
        }

        throw new AplicacaoExcecao("Você não tem permissão para executar esta operação.", StatusCodes.Status403Forbidden);
    }

    private async Task ValidarPermissoesExistentesAsync(IEnumerable<long> permissaoIds)
    {
        var idsDistintos = permissaoIds.Distinct().ToList();
        if (idsDistintos.Count == 0)
            return;

        var catalogo = await _permissaoRepository.ListarTodasPermissoesAsync();
        var idsValidos = catalogo.Select(p => p.Id).ToHashSet();

        if (idsDistintos.Any(id => !idsValidos.Contains(id)))
            throw AplicacaoExcecao.DadoInvalido("Uma ou mais permissões informadas são inválidas.");
    }

    private async Task GarantirCatalogoNoBancoAsync()
    {
        await _permissaoRepository.GarantirCatalogoPermissoesAsync(ObterCatalogoPadrao());
    }

    private async Task GarantirGruposPadraoAsync(long empresaId)
    {
        var existentes = await _permissaoRepository.ListarGruposDaEmpresaAsync(empresaId);
        if (existentes.Count > 0)
            return;

        var catalogo = await _permissaoRepository.ListarTodasPermissoesAsync();

        var grupoProprietario = await _permissaoRepository.AdicionarGrupoAsync(new GrupoPermissao
        {
            EmpresaId = empresaId,
            Nome = ConstantesAutenticacao.Papeis.Proprietario
        });
        await _permissaoRepository.AtualizarPermissoesDoGrupoAsync(
            grupoProprietario.Id,
            catalogo.Select(p => p.Id).ToList());

        var codigosPadraoBarbeiro = new HashSet<string>
        {
            "agenda.lancar",
            "agenda.consultar_propria",
            "historico.consultar_proprio",
            "comissoes.consultar_proprias"
        };

        var grupoBarbeiro = await _permissaoRepository.AdicionarGrupoAsync(new GrupoPermissao
        {
            EmpresaId = empresaId,
            Nome = ConstantesAutenticacao.Papeis.Barbeiro
        });
        await _permissaoRepository.AtualizarPermissoesDoGrupoAsync(
            grupoBarbeiro.Id,
            catalogo.Where(p => codigosPadraoBarbeiro.Contains(p.Codigo)).Select(p => p.Id).ToList());
    }

    private static List<Permissao> ObterCatalogoPadrao() =>
    [
        new() { Codigo = "barbearia.gerenciar", Nome = "Gerenciar barbearia", Modulo = "Barbearia" },
        new() { Codigo = "clientes.cadastrar", Nome = "Cadastrar clientes", Modulo = "Clientes" },
        new() { Codigo = "servicos.cadastrar", Nome = "Cadastrar serviços", Modulo = "Serviços" },
        new() { Codigo = "profissionais.gerenciar", Nome = "Gerenciar profissionais", Modulo = "Profissionais" },
        new() { Codigo = "agenda.lancar", Nome = "Lançar agendamentos", Modulo = "Agenda" },
        new() { Codigo = "agenda.consultar_geral", Nome = "Consultar agenda geral", Modulo = "Agenda" },
        new() { Codigo = "agenda.consultar_propria", Nome = "Consultar própria agenda", Modulo = "Agenda" },
        new() { Codigo = "historico.consultar_proprio", Nome = "Consultar histórico próprio", Modulo = "Agenda" },
        new() { Codigo = "comissoes.consultar_proprias", Nome = "Consultar comissões próprias", Modulo = "Financeiro" },
        new() { Codigo = "usuarios.gerenciar", Nome = "Gerenciar usuários", Modulo = "Usuários" },
        new() { Codigo = "permissoes.gerenciar", Nome = "Gerenciar permissões", Modulo = "Permissões" },
        new() { Codigo = "financeiro.consultar_geral", Nome = "Consultar financeiro geral", Modulo = "Financeiro" }
    ];
}
