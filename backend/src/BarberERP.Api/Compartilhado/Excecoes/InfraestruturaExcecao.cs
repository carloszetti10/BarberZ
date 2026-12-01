namespace BarberERP.Api.Compartilhado.Excecoes;

/// <summary>
/// Exceção lançada em falhas técnicas ou violações internas graves
/// (ex.: banco de dados indisponível, falha de serviço externo, tentativa de gravar dado de outra empresa).
/// O tratador global sempre devolve HTTP 500 com mensagem genérica e grava o detalhe técnico no log.
/// </summary>
public class InfraestruturaExcecao : Exception
{
    /// <summary>
    /// Cria uma exceção de infraestrutura descrevendo o erro técnico para registro em log.
    /// </summary>
    public InfraestruturaExcecao(string mensagemTecnica, Exception? excecaoInterna = null)
        : base(mensagemTecnica, excecaoInterna)
    {
    }
}
