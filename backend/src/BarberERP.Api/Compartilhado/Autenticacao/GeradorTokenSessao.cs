using System.Security.Cryptography;
using System.Text;

namespace BarberERP.Api.Compartilhado.Autenticacao;

/// <summary>
/// Gera tokens aleatórios de 256 bits (enviados no cookie HttpOnly) e calcula hashes SHA-256.
/// Nunca salvamos o token bruto nem o e-mail puro nos rastros — apenas os hashes.
/// </summary>
public static class GeradorTokenSessao
{
    /// <summary>
    /// Gera um par (TokenBruto para o cookie, Hash para salvar na tabela sessao).
    /// </summary>
    public static (string TokenBruto, string Hash) Gerar()
    {
        var bytesAleatorios = RandomNumberGenerator.GetBytes(32); // 256 bits
        var tokenBruto = Convert.ToBase64String(bytesAleatorios)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");

        return (tokenBruto, CalcularHash(tokenBruto));
    }

    /// <summary>
    /// Calcula o hash SHA-256 em hexadecimal (64 caracteres) de um texto.
    /// </summary>
    public static string CalcularHash(string texto)
    {
        var bytesHash = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(bytesHash).ToLowerInvariant();
    }

    /// <summary>
    /// Normaliza o e-mail (minúsculo e sem espaços) e retorna seu hash SHA-256.
    /// </summary>
    public static string CalcularHashEmail(string email)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();
        return CalcularHash(emailNormalizado);
    }
}
