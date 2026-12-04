using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Modulos.AdminSistema.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Services;
using BarberERP.Api.Modulos.Usuarios.Models;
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
                ExigeTrocaSenha = adm.ExigeTrocaSenha,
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
            ExigeTrocaSenha = usuario.ExigeTrocaSenha,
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
                ExigeTrocaSenha = adm.ExigeTrocaSenha,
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
            ExigeTrocaSenha = usuario.ExigeTrocaSenha,
            Ativo = usuario.Ativo
        };
    }

    public async Task<List<VinculoBarbeariaDto>> ListarBarbeariasAtivasDoUsuarioAsync(long usuarioId)
    {
        var vinculos = await _usuarioRepository.ListarVinculosAtivosAsync(usuarioId);
        return vinculos.Select(ParaVinculoDto).ToList();
    }

    public async Task<VinculoBarbeariaDto?> ValidarAcessoSessaoAsync(long usuarioId, long empresaId)
    {
        var vinculo = await _usuarioRepository.ObterVinculoAtivoAsync(usuarioId, empresaId);
        return vinculo == null ? null : ParaVinculoDto(vinculo);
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

    private static VinculoBarbeariaDto ParaVinculoDto(UsuarioEmpresa v)
    {
        var perfisAtivos = v.Perfis
            .Where(up => up.Perfil != null && up.Perfil.Ativo)
            .Select(up => up.Perfil)
            .ToList();

        var ehProprietario = perfisAtivos.Any(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);
        var papel = ehProprietario
            ? ConstantesAutenticacao.Papeis.Proprietario
            : ConstantesAutenticacao.Papeis.Colaborador;

        return new VinculoBarbeariaDto
        {
            EmpresaId = v.EmpresaId,
            NomeEmpresa = v.Empresa.Nome,
            CorPrimaria = v.Empresa.CorPrimaria,
            Papel = papel,
            Perfis = perfisAtivos.Select(p => p.Nome).OrderBy(n => n).ToList()
        };
    }
}
