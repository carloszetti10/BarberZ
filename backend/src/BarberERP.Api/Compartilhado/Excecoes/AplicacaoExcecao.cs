using Microsoft.AspNetCore.Http;

namespace BarberERP.Api.Compartilhado.Excecoes;

/// <summary>
/// Exceção lançada quando ocorre violação de regra de negócio ou dado inválido enviado pelo cliente
/// (ex.: cliente não encontrado, horário já ocupado, senha fora do padrão).
/// O tratador global devolve status 400, 404 ou 409 com a mensagem amigável para o usuário.
/// </summary>
public class AplicacaoExcecao : Exception
{
    /// <summary>
    /// Código de status HTTP associado ao erro (400, 404 ou 409).
    /// </summary>
    public int CodigoStatusHttp { get; }

    /// <summary>
    /// Cria uma exceção de aplicação com mensagem amigável e status HTTP (padrão 400 Bad Request).
    /// </summary>
    public AplicacaoExcecao(
        string mensagem,
        int codigoStatusHttp = StatusCodes.Status400BadRequest,
        Exception? excecaoInterna = null)
        : base(mensagem, excecaoInterna)
    {
        CodigoStatusHttp = codigoStatusHttp;
    }

    /// <summary>
    /// Cria uma exceção para dados inválidos ou regra de negócio violada (HTTP 400).
    /// </summary>
    public static AplicacaoExcecao DadoInvalido(string mensagem) =>
        new(mensagem, StatusCodes.Status400BadRequest);

    /// <summary>
    /// Cria uma exceção quando o registro solicitado não existe ou não pertence à barbearia ativa (HTTP 404).
    /// </summary>
    public static AplicacaoExcecao NaoEncontrado(string mensagem) =>
        new(mensagem, StatusCodes.Status404NotFound);

    /// <summary>
    /// Cria uma exceção para conflitos de estado ou concorrência, como horário já ocupado (HTTP 409).
    /// </summary>
    public static AplicacaoExcecao Conflito(string mensagem) =>
        new(mensagem, StatusCodes.Status409Conflict);
}
