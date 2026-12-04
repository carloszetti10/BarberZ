namespace BarberERP.Api.Compartilhado.Autorizacao;

/// <summary>
/// Catálogo oficial de códigos de permissões do sistema.
/// Os códigos são globais e sincronizados com a tabela "permissoes" na inicialização.
/// </summary>
public static class CatalogoPermissoes
{
    public const string EmpresaVisualizar = "empresa.visualizar";
    public const string EmpresaEditar = "empresa.editar";
    public const string ParametrosVisualizar = "parametros.visualizar";
    public const string ParametrosEditar = "parametros.editar";

    public const string UsuariosVisualizar = "usuarios.visualizar";
    public const string UsuariosCriar = "usuarios.criar";
    public const string UsuariosEditar = "usuarios.editar";
    public const string UsuariosInativar = "usuarios.inativar";
    public const string UsuariosPermissoesGerenciar = "usuarios.permissoes.gerenciar";
    public const string PerfisVisualizar = "perfis.visualizar";
    public const string PerfisGerenciar = "perfis.gerenciar";

    public const string ClientesVisualizar = "clientes.visualizar";
    public const string ClientesCriar = "clientes.criar";
    public const string ClientesEditar = "clientes.editar";
    public const string ClientesExcluir = "clientes.excluir";

    public const string ServicosVisualizar = "servicos.visualizar";
    public const string ServicosCriar = "servicos.criar";
    public const string ServicosEditar = "servicos.editar";
    public const string ServicosExcluir = "servicos.excluir";

    public const string ProfissionaisVisualizar = "profissionais.visualizar";
    public const string ProfissionaisCriar = "profissionais.criar";
    public const string ProfissionaisEditar = "profissionais.editar";
    public const string ProfissionaisExcluir = "profissionais.excluir";

    public const string AgendaVisualizarPropria = "agenda.visualizar_propria";
    public const string AgendaVisualizarTodas = "agenda.visualizar_todas";
    public const string AgendaAgendamentosCriar = "agenda.agendamentos.criar";
    public const string AgendaAgendamentosEditar = "agenda.agendamentos.editar";
    public const string AgendaAgendamentosCancelar = "agenda.agendamentos.cancelar";
    public const string AgendaBloqueiosGerenciar = "agenda.bloqueios.gerenciar";

    public const string AuditoriaVisualizar = "auditoria.visualizar";

    public const string FinanceiroVisualizar = "financeiro.visualizar";
    public const string FinanceiroRegistrar = "financeiro.registrar";

    public sealed record DefinicaoPermissao(string Codigo, string Modulo, string Nome, string Descricao);

    /// <summary>
    /// Lista completa de permissões sincronizadas com o banco de dados.
    /// </summary>
    public static IReadOnlyList<DefinicaoPermissao> Todas { get; } =
    [
        new(EmpresaVisualizar, "Empresa", "Visualizar estabelecimento", "Permite visualizar os dados do estabelecimento"),
        new(EmpresaEditar, "Empresa", "Editar estabelecimento", "Permite editar os dados e identidade visual do estabelecimento"),
        new(ParametrosVisualizar, "Empresa", "Visualizar parâmetros", "Permite consultar parâmetros de funcionamento"),
        new(ParametrosEditar, "Empresa", "Editar parâmetros", "Permite alterar parâmetros de funcionamento"),

        new(UsuariosVisualizar, "Usuários", "Visualizar usuários", "Permite listar usuários e consultar permissões efetivas"),
        new(UsuariosCriar, "Usuários", "Criar usuários", "Permite cadastrar novos colaboradores e usuários no estabelecimento"),
        new(UsuariosEditar, "Usuários", "Editar usuários", "Permite editar dados e perfis de usuários do estabelecimento"),
        new(UsuariosInativar, "Usuários", "Inativar usuários", "Permite ativar ou inativar o vínculo de usuários"),
        new(UsuariosPermissoesGerenciar, "Usuários", "Gerenciar exceções de usuários", "Permite conceder ou negar exceções individuais de permissão"),
        new(PerfisVisualizar, "Perfis", "Visualizar perfis", "Permite consultar perfis de acesso e catálogo de permissões"),
        new(PerfisGerenciar, "Perfis", "Gerenciar perfis", "Permite criar, editar, inativar e definir permissões de perfis"),

        new(ClientesVisualizar, "Clientes", "Visualizar clientes", "Permite consultar o cadastro de clientes"),
        new(ClientesCriar, "Clientes", "Criar clientes", "Permite cadastrar novos clientes"),
        new(ClientesEditar, "Clientes", "Editar clientes", "Permite atualizar dados de clientes"),
        new(ClientesExcluir, "Clientes", "Excluir clientes", "Permite remover clientes"),

        new(ServicosVisualizar, "Serviços", "Visualizar serviços", "Permite consultar serviços e combos"),
        new(ServicosCriar, "Serviços", "Criar serviços", "Permite cadastrar serviços e combos"),
        new(ServicosEditar, "Serviços", "Editar serviços", "Permite editar serviços e combos"),
        new(ServicosExcluir, "Serviços", "Excluir serviços", "Permite excluir serviços e combos"),

        new(ProfissionaisVisualizar, "Colaboradores", "Visualizar colaboradores", "Permite consultar a equipe de colaboradores"),
        new(ProfissionaisCriar, "Colaboradores", "Criar colaboradores", "Permite cadastrar colaboradores"),
        new(ProfissionaisEditar, "Colaboradores", "Editar colaboradores", "Permite editar colaboradores"),
        new(ProfissionaisExcluir, "Colaboradores", "Excluir colaboradores", "Permite remover colaboradores"),

        new(AgendaVisualizarPropria, "Agenda", "Visualizar própria agenda", "Permite consultar os próprios agendamentos"),
        new(AgendaVisualizarTodas, "Agenda", "Visualizar todas as agendas", "Permite consultar a agenda de todos os colaboradores"),
        new(AgendaAgendamentosCriar, "Agenda", "Criar agendamentos", "Permite lançar novos agendamentos"),
        new(AgendaAgendamentosEditar, "Agenda", "Editar agendamentos", "Permite alterar agendamentos"),
        new(AgendaAgendamentosCancelar, "Agenda", "Cancelar agendamentos", "Permite cancelar agendamentos"),
        new(AgendaBloqueiosGerenciar, "Agenda", "Gerenciar bloqueios", "Permite gerenciar bloqueios de horário"),

        new(AuditoriaVisualizar, "Auditoria", "Visualizar auditoria", "Permite consultar registros de auditoria"),

        new(FinanceiroVisualizar, "Financeiro", "Visualizar financeiro", "Permite consultar movimentações financeiras e caixa"),
        new(FinanceiroRegistrar, "Financeiro", "Registrar financeiro", "Permite registrar lançamentos financeiros")
    ];

    /// <summary>
    /// Permissões concedidas por padrão ao perfil Colaborador na criação de um estabelecimento.
    /// </summary>
    public static IReadOnlySet<string> PadraoColaborador { get; } = new HashSet<string>
    {
        AgendaVisualizarPropria,
        AgendaAgendamentosCriar,
        AgendaAgendamentosEditar,
        AgendaAgendamentosCancelar,
        ClientesVisualizar,
        ClientesCriar,
        ClientesEditar,
        ServicosVisualizar,
        ProfissionaisVisualizar
    };
}
