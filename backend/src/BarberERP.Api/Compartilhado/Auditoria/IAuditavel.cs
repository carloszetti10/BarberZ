namespace BarberERP.Api.Compartilhado.Auditoria;

/// <summary>
/// Interface marcadora para entidades de domínio que devem ter suas alterações
/// gravadas automaticamente na tabela "auditoria" pelo AuditoriaInterceptor.
/// Exemplos: agendamentos, pagamentos, preços de serviços, permissões e parâmetros.
/// </summary>
public interface IAuditavel
{
}
