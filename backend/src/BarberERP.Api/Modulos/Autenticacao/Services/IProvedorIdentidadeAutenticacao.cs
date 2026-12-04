namespace BarberERP.Api.Modulos.Autenticacao.Services;

/// <summary>
/// Contrato simples para o módulo Autenticação consultar usuários e seus estabelecimentos
/// sem acessar diretamente os repositórios ou modelos dos módulos Usuarios e Empresas.
/// </summary>
public interface IProvedorIdentidadeAutenticacao
{
    Task<UsuarioCredenciaisDto?> BuscarUsuarioPorEmailAsync(string email);
    Task<UsuarioCredenciaisDto?> BuscarUsuarioPorIdAsync(long usuarioId, bool ehAdmSistema = false);
    Task<List<VinculoBarbeariaDto>> ListarBarbeariasAtivasDoUsuarioAsync(long usuarioId);
    Task<VinculoBarbeariaDto?> ValidarAcessoSessaoAsync(long usuarioId, long empresaId);
    Task<bool> ValidarAdmSistemaAtivoAsync(long usuarioId);
    Task AtualizarHashSenhaAsync(long usuarioId, string novoHashSenha, bool ehAdmSistema = false);
}

/// <summary>
/// Dados mínimos do usuário necessários para validar login e troca de senha.
/// </summary>
public class UsuarioCredenciaisDto
{
    public long UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HashSenha { get; set; } = string.Empty;
    public bool EhAdmSistema { get; set; }
    public bool ExigeTrocaSenha { get; set; }
    public bool Ativo { get; set; }
}

/// <summary>
/// Vínculo ativo entre um usuário e um estabelecimento.
/// </summary>
public class VinculoBarbeariaDto
{
    public long EmpresaId { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string? CorPrimaria { get; set; }
    public string Papel { get; set; } = string.Empty;
    public List<string> Perfis { get; set; } = new();
}
