namespace BarberERP.Api.Modulos.Autenticacao.Models;

/// <summary>
/// Representa uma sessão de login ativa ou encerrada de um usuário em uma barbearia específica.
/// O token bruto enviado no cookie HttpOnly nunca é salvo aqui — apenas o seu hash SHA-256.
/// </summary>
public class Sessao
{
    /// <summary>
    /// Identificador único da sessão no banco de dados.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Identificador do usuário da barbearia dono desta sessão (nulo quando for AdmSistema).
    /// </summary>
    public long? UsuarioId { get; set; }

    /// <summary>
    /// Identificador do Administrador Master dono desta sessão (nulo para usuários das barbearias).
    /// </summary>
    public long? AdministradorSistemaId { get; set; }

    /// <summary>
    /// Identificador da barbearia (empresa) selecionada e fixada nesta sessão.
    /// Nulo quando o usuário autenticado é AdmSistema (atua no nível da plataforma).
    /// </summary>
    public long? EmpresaId { get; set; }

    /// <summary>
    /// Papel exercido pelo usuário dentro da empresa ativa (ex.: "Proprietario", "Barbeiro").
    /// </summary>
    public string Papel { get; set; } = string.Empty;

    /// <summary>
    /// Hash SHA-256 do token aleatório de 256 bits armazenado no cookie do navegador.
    /// </summary>
    public string HashToken { get; set; } = string.Empty;

    /// <summary>
    /// Endereço IP de onde a sessão foi iniciada ou utilizada.
    /// </summary>
    public string? EnderecoIp { get; set; }

    /// <summary>
    /// Identificação do navegador ou dispositivo (User-Agent) exibida na tela "Minha conta".
    /// </summary>
    public string? AgenteUsuario { get; set; }

    /// <summary>
    /// Data e hora em UTC de criação da sessão.
    /// </summary>
    public DateTime CriadoEm { get; set; }

    /// <summary>
    /// Data e hora em UTC da última requisição autenticada com esta sessão (usado para expiração por inatividade).
    /// </summary>
    public DateTime UltimoAcessoEm { get; set; }

    /// <summary>
    /// Data e hora limite em UTC em que a sessão expira definitivamente (máximo padrão de 14 dias).
    /// </summary>
    public DateTime ExpiraEm { get; set; }

    /// <summary>
    /// Data e hora em UTC em que a sessão foi revogada (logout manual, troca de senha ou encerramento remoto).
    /// Quando nulo, a sessão não foi revogada.
    /// </summary>
    public DateTime? RevogadaEm { get; set; }
}
