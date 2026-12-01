using BarberERP.Api.Modulos.Autenticacao.Models;

namespace BarberERP.Api.Modulos.Autenticacao.Repositories;

/// <summary>
/// Contrato do repositório responsável por registrar e consultar o rastro de segurança
/// (tentativas de login e eventos de segurança).
/// </summary>
public interface IRastroSegurancaRepository
{
    /// <summary>
    /// Registra uma tentativa de login (com sucesso ou falha) na tabela "tentativa_login".
    /// </summary>
    Task RegistrarTentativaLoginAsync(TentativaLogin tentativaLogin);

    /// <summary>
    /// Conta quantas falhas de login ocorreram para um mesmo hash de e-mail dentro de uma janela de tempo.
    /// Usado para aplicar o bloqueio após 5 falhas em 15 minutos.
    /// </summary>
    Task<int> ContarFalhasRecentesPorEmailAsync(string hashEmail, DateTime inicioJanelaUtc);

    /// <summary>
    /// Conta quantas tentativas de login partiram de um mesmo endereço IP dentro de uma janela de tempo.
    /// Usado para aplicar o limite de 10 tentativas por minuto por IP.
    /// </summary>
    Task<int> ContarTentativasRecentesPorIpAsync(string enderecoIp, DateTime inicioJanelaUtc);

    /// <summary>
    /// Grava um evento na trilha de segurança (login, logout, revogação de sessão, troca de senha).
    /// </summary>
    Task RegistrarEventoSegurancaAsync(EventoSeguranca eventoSeguranca);
}
