using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Regras de negócio para cadastro e edição de usuários da barbearia (Proprietario ou Barbeiro).
/// </summary>
public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPermissaoRepository _permissaoRepository;
    private readonly IPermissaoService _permissaoService;
    private readonly IUsuarioLogado _usuarioLogado;
    private readonly PasswordHasher<object> _passwordHasher = new();

    public UsuarioService(
        IUsuarioRepository usuarioRepository,
        IPermissaoRepository permissaoRepository,
        IPermissaoService permissaoService,
        IUsuarioLogado usuarioLogado)
    {
        _usuarioRepository = usuarioRepository;
        _permissaoRepository = permissaoRepository;
        _permissaoService = permissaoService;
        _usuarioLogado = usuarioLogado;
    }

    public async Task<ResultadoPaginadoDto<UsuarioBarbeariaDto>> ListarPaginadoAsync(FiltroPaginadoDto filtro)
    {
        await _permissaoService.ExigirPermissaoAsync("usuarios.gerenciar");

        filtro.Normalizar();
        var (itens, total) = await _usuarioRepository.ListarPaginadoPorEmpresaAsync(_usuarioLogado.EmpresaId, filtro);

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
        await _permissaoService.ExigirPermissaoAsync("usuarios.gerenciar");

        if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Email))
            throw AplicacaoExcecao.DadoInvalido("Nome e e-mail são obrigatórios.");

        var empresaId = _usuarioLogado.EmpresaId;

        // Valida que o grupo selecionado pertence à barbearia ativa.
        var grupo = await _permissaoRepository.ObterGrupoPorIdAsync(dto.GrupoId, empresaId);
        if (grupo == null)
            throw AplicacaoExcecao.NaoEncontrado("Grupo de permissões não encontrado para esta barbearia.");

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
                throw AplicacaoExcecao.Conflito("Este e-mail já está cadastrado nesta barbearia.");
        }

        // Vincula o usuário ao grupo escolhido; automaticamente herda todas as permissões do grupo.
        var vinculo = new UsuarioEmpresa
        {
            UsuarioId = usuario.Id,
            EmpresaId = empresaId,
            GrupoId = grupo.Id,
            Papel = grupo.Nome,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };

        await _usuarioRepository.AdicionarVinculoAsync(vinculo);
        vinculo.Usuario = usuario;
        vinculo.Grupo = grupo;

        return ParaDto(vinculo);
    }

    public async Task<UsuarioBarbeariaDto> AtualizarAsync(long usuarioEmpresaId, AtualizarUsuarioBarbeariaDto dto)
    {
        await _permissaoService.ExigirPermissaoAsync("usuarios.gerenciar");

        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw AplicacaoExcecao.DadoInvalido("O nome é obrigatório.");

        var empresaId = _usuarioLogado.EmpresaId;
        var vinculo = await _usuarioRepository.ObterVinculoPorIdAsync(usuarioEmpresaId, empresaId);
        if (vinculo == null)
            throw AplicacaoExcecao.NaoEncontrado("Usuário não encontrado nesta barbearia.");

        var grupo = await _permissaoRepository.ObterGrupoPorIdAsync(dto.GrupoId, empresaId);
        if (grupo == null)
            throw AplicacaoExcecao.NaoEncontrado("Grupo de permissões não encontrado para esta barbearia.");

        vinculo.Usuario.Nome = dto.Nome.Trim();
        vinculo.Usuario.Telefone = dto.Telefone?.Trim();
        await _usuarioRepository.AtualizarAsync(vinculo.Usuario);

        vinculo.GrupoId = grupo.Id;
        vinculo.Papel = grupo.Nome;
        vinculo.Ativo = dto.Ativo;
        vinculo.Grupo = grupo;

        await _usuarioRepository.AtualizarVinculoAsync(vinculo);
        return ParaDto(vinculo);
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
        GrupoId = vinculo.GrupoId,
        NomeGrupo = vinculo.Grupo?.Nome ?? vinculo.Papel,
        Ativo = vinculo.Ativo,
        ExigeTrocaSenha = vinculo.Usuario.ExigeTrocaSenha,
        CriadoEm = vinculo.CriadoEm
    };
}
