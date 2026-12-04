using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using Microsoft.AspNetCore.Http;

namespace BarberERP.Api.Modulos.Usuarios.Services;

public class PerfilService : IPerfilService
{
    private readonly IPerfilRepository _perfilRepository;
    private readonly IPermissaoRepository _permissaoRepository;
    private readonly IPermissaoService _permissaoService;
    private readonly IUsuarioLogado _usuarioLogado;

    public PerfilService(
        IPerfilRepository perfilRepository,
        IPermissaoRepository permissaoRepository,
        IPermissaoService permissaoService,
        IUsuarioLogado usuarioLogado)
    {
        _perfilRepository = perfilRepository;
        _permissaoRepository = permissaoRepository;
        _permissaoService = permissaoService;
        _usuarioLogado = usuarioLogado;
    }

    public async Task<ResultadoPaginadoDto<PerfilDto>> ListarPaginadoAsync(FiltroPerfilDto filtro)
    {
        var empresaId = _usuarioLogado.EmpresaId;
        await _permissaoService.GarantirCatalogoEPerfisPadraoAsync(empresaId);

        filtro.Normalizar();
        var (itens, total) = await _perfilRepository.ListarPaginadoAsync(empresaId, filtro);

        return new ResultadoPaginadoDto<PerfilDto>
        {
            Itens = itens.Select(ParaDto).ToList(),
            Pagina = filtro.Pagina,
            TamanhoPagina = filtro.TamanhoPagina,
            TotalItens = total
        };
    }

    public async Task<PerfilDto> ObterPorIdAsync(long perfilId)
    {
        var perfil = await _perfilRepository.ObterPorIdAsync(perfilId, _usuarioLogado.EmpresaId);
        if (perfil == null)
            throw AplicacaoExcecao.NaoEncontrado("Perfil não encontrado.");

        return ParaDto(perfil);
    }

    public async Task<PerfilDto> CriarAsync(CriarPerfilDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw AplicacaoExcecao.DadoInvalido("O nome do perfil é obrigatório.");

        var empresaId = _usuarioLogado.EmpresaId;
        await _permissaoService.GarantirCatalogoEPerfisPadraoAsync(empresaId);

        if (await _perfilRepository.ExisteNomeNaEmpresaAsync(empresaId, dto.Nome))
            throw AplicacaoExcecao.Conflito("Já existe um perfil com este nome neste estabelecimento.");

        var perfil = new Perfil
        {
            EmpresaId = empresaId,
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Sistema = false,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };

        await _perfilRepository.AdicionarAsync(perfil);
        return ParaDto(perfil);
    }

    public async Task<PerfilDto> AtualizarAsync(long perfilId, AtualizarPerfilDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw AplicacaoExcecao.DadoInvalido("O nome do perfil é obrigatório.");

        var empresaId = _usuarioLogado.EmpresaId;
        var perfil = await _perfilRepository.ObterPorIdAsync(perfilId, empresaId);
        if (perfil == null)
            throw AplicacaoExcecao.NaoEncontrado("Perfil não encontrado.");

        if (perfil.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario && !dto.Ativo)
            throw AplicacaoExcecao.DadoInvalido("O perfil Proprietário não pode ser inativado.");

        if (await _perfilRepository.ExisteNomeNaEmpresaAsync(empresaId, dto.Nome, perfilId))
            throw AplicacaoExcecao.Conflito("Já existe um perfil com este nome neste estabelecimento.");

        perfil.Nome = dto.Nome.Trim();
        perfil.Descricao = dto.Descricao?.Trim();
        perfil.Ativo = dto.Ativo;

        await _perfilRepository.AtualizarAsync(perfil);
        _permissaoService.InvalidarCacheEmpresa(empresaId);

        return ParaDto(perfil);
    }

    public async Task ExcluirAsync(long perfilId)
    {
        var empresaId = _usuarioLogado.EmpresaId;
        var perfil = await _perfilRepository.ObterPorIdAsync(perfilId, empresaId);
        if (perfil == null)
            throw AplicacaoExcecao.NaoEncontrado("Perfil não encontrado.");

        if (perfil.Sistema)
            throw AplicacaoExcecao.DadoInvalido("Perfis padrão do sistema não podem ser excluídos.");

        var qtdUsuarios = await _perfilRepository.ContarUsuariosVinculadosAsync(perfilId, empresaId);
        if (qtdUsuarios > 0)
            throw AplicacaoExcecao.Conflito("Não é possível excluir um perfil que possui usuários vinculados. Inative-o se necessário.");

        await _perfilRepository.RemoverAsync(perfil);
        _permissaoService.InvalidarCacheEmpresa(empresaId);
    }

    public async Task DefinirPermissoesAsync(long perfilId, DefinirPermissoesPerfilDto dto)
    {
        var empresaId = _usuarioLogado.EmpresaId;
        var perfil = await _perfilRepository.ObterPorIdAsync(perfilId, empresaId);
        if (perfil == null)
            throw AplicacaoExcecao.NaoEncontrado("Perfil não encontrado.");

        if (perfil.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario)
            throw AplicacaoExcecao.DadoInvalido("As permissões do perfil Proprietário são fixas e completas.");

        var catalogo = await _permissaoRepository.ListarPermissoesAtivasAsync();
        var porCodigo = catalogo.ToDictionary(p => p.Codigo, StringComparer.OrdinalIgnoreCase);

        // Sem escalada de privilégio: só permite conceder permissões que o usuário atual já possui.
        var permissoesAtuais = (await _permissaoService.ListarCodigosPermissoesEfetivasAsync(
            _usuarioLogado.UsuarioId, empresaId)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var idsParaSalvar = new List<long>();
        foreach (var codigo in dto.CodigosPermissoes.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!porCodigo.TryGetValue(codigo, out var perm))
                throw AplicacaoExcecao.DadoInvalido($"Permissão '{codigo}' inválida.");

            if (!permissoesAtuais.Contains(perm.Codigo))
                throw new AplicacaoExcecao(
                    $"Você não pode atribuir a permissão '{perm.Codigo}' porque não a possui.",
                    StatusCodes.Status403Forbidden);

            idsParaSalvar.Add(perm.Id);
        }

        await _perfilRepository.AtualizarPermissoesDoPerfilAsync(perfilId, empresaId, idsParaSalvar);
        _permissaoService.InvalidarCacheEmpresa(empresaId);
    }

    private static PerfilDto ParaDto(Perfil perfil) => new()
    {
        Id = perfil.Id,
        Nome = perfil.Nome,
        Descricao = perfil.Descricao,
        Codigo = perfil.Codigo,
        Sistema = perfil.Sistema,
        Ativo = perfil.Ativo,
        QuantidadeUsuarios = perfil.Usuarios.Count,
        CodigosPermissoes = perfil.Permissoes
            .Where(pp => pp.Permissao.Ativo)
            .Select(pp => pp.Permissao.Codigo)
            .OrderBy(c => c)
            .ToList()
    };
}
