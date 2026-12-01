using BarberERP.Api.Modulos.Autenticacao.Services;
using BarberERP.Api.Modulos.Usuarios.Repositories;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Implementação de IProvedorIdentidadeAutenticacao usando o repositório do módulo Usuários.
/// Mantém o módulo Autenticação desacoplado dos modelos internos de Usuários e Empresas.
/// </summary>
public class ProvedorIdentidadeAutenticacao : IProvedorIdentidadeAutenticacao
{
    private readonly IUsuarioRepository _usuarioRepository;

    public ProvedorIdentidadeAutenticacao(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<UsuarioCredenciaisDto?> BuscarUsuarioPorEmailAsync(string email)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);

        if (usuario == null)
            return null;

        return new UsuarioCredenciaisDto
        {
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            HashSenha = usuario.HashSenha,
            Ativo = usuario.Ativo
        };
    }

    public async Task<UsuarioCredenciaisDto?> BuscarUsuarioPorIdAsync(long usuarioId)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId);
        if (usuario == null)
            return null;

        return new UsuarioCredenciaisDto
        {
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            HashSenha = usuario.HashSenha,
            Ativo = usuario.Ativo
        };
    }

    public async Task<List<VinculoBarbeariaDto>> ListarBarbeariasAtivasDoUsuarioAsync(long usuarioId)
    {
        var vinculos = await _usuarioRepository.ListarVinculosAtivosAsync(usuarioId);

        return vinculos.Select(v => new VinculoBarbeariaDto
        {
            EmpresaId = v.EmpresaId,
            NomeEmpresa = v.Empresa.Nome,
            Papel = v.Papel
        }).ToList();
    }

    public async Task<VinculoBarbeariaDto?> ValidarAcessoSessaoAsync(long usuarioId, long empresaId)
    {
        var vinculo = await _usuarioRepository.ObterVinculoAtivoAsync(usuarioId, empresaId);
        if (vinculo == null)
            return null;

        return new VinculoBarbeariaDto
        {
            EmpresaId = vinculo.EmpresaId,
            NomeEmpresa = vinculo.Empresa.Nome,
            Papel = vinculo.Papel
        };
    }

    public async Task AtualizarHashSenhaAsync(long usuarioId, string novoHashSenha)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId);
        if (usuario == null)
            return;

        usuario.HashSenha = novoHashSenha;
        await _usuarioRepository.AtualizarAsync(usuario);
    }
}
