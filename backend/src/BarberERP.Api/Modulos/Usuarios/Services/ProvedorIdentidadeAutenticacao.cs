using BarberERP.Api.Modulos.AdminSistema.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Services;
using BarberERP.Api.Modulos.Usuarios.Repositories;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Implementação de IProvedorIdentidadeAutenticacao consultando "administradores_sistema" e "usuario".
/// </summary>
public class ProvedorIdentidadeAutenticacao : IProvedorIdentidadeAutenticacao
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IAdmSistemaRepository _admRepository;

    public ProvedorIdentidadeAutenticacao(
        IUsuarioRepository usuarioRepository,
        IAdmSistemaRepository admRepository)
    {
        _usuarioRepository = usuarioRepository;
        _admRepository = admRepository;
    }

    public async Task<UsuarioCredenciaisDto?> BuscarUsuarioPorEmailAsync(string email)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();

        // Verifica primeiro na tabela isolada de Administradores Master.
        var adm = await _admRepository.ObterPorEmailAsync(emailNormalizado);
        if (adm != null)
        {
            return new UsuarioCredenciaisDto
            {
                UsuarioId = adm.Id,
                Nome = adm.Nome,
                Email = adm.Email,
                HashSenha = adm.HashSenha,
                EhAdmSistema = true,
                Ativo = adm.Ativo
            };
        }

        var usuario = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);
        if (usuario == null)
            return null;

        return new UsuarioCredenciaisDto
        {
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            HashSenha = usuario.HashSenha,
            EhAdmSistema = false,
            Ativo = usuario.Ativo
        };
    }

    public async Task<UsuarioCredenciaisDto?> BuscarUsuarioPorIdAsync(long usuarioId, bool ehAdmSistema = false)
    {
        if (ehAdmSistema)
        {
            var adm = await _admRepository.ObterPorIdAsync(usuarioId);
            if (adm == null)
                return null;

            return new UsuarioCredenciaisDto
            {
                UsuarioId = adm.Id,
                Nome = adm.Nome,
                Email = adm.Email,
                HashSenha = adm.HashSenha,
                EhAdmSistema = true,
                Ativo = adm.Ativo
            };
        }

        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId);
        if (usuario == null)
            return null;

        return new UsuarioCredenciaisDto
        {
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            HashSenha = usuario.HashSenha,
            EhAdmSistema = false,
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

    public async Task<bool> ValidarAdmSistemaAtivoAsync(long admId)
    {
        var adm = await _admRepository.ObterPorIdAsync(admId);
        return adm != null && adm.Ativo;
    }

    public async Task AtualizarHashSenhaAsync(long usuarioId, string novoHashSenha, bool ehAdmSistema = false)
    {
        if (ehAdmSistema)
        {
            var adm = await _admRepository.ObterPorIdAsync(usuarioId);
            if (adm == null)
                return;

            adm.HashSenha = novoHashSenha;
            adm.ExigeTrocaSenha = false;
            await _admRepository.AtualizarAsync(adm);
            return;
        }

        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId);
        if (usuario == null)
            return;

        usuario.HashSenha = novoHashSenha;
        usuario.ExigeTrocaSenha = false;
        await _usuarioRepository.AtualizarAsync(usuario);
    }
}
