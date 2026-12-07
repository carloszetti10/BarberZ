import type { DashboardResumo } from "../types/dashboard";

const resumoBaseDashboard: DashboardResumo = {
  indicadores: [
    {
      titulo: "Agendamentos de hoje",
      valor: "—",
      detalhe: "Módulo em implantação",
      icone: "calendar",
    },
    {
      titulo: "Faturamento do dia",
      valor: "—",
      detalhe: "Módulo em implantação",
      icone: "banknote",
    },
    {
      titulo: "Clientes novos na semana",
      valor: "—",
      detalhe: "Módulo em implantação",
      icone: "user-plus",
    },
  ],
  atalhos: [
    { chave: "agenda", titulo: "Agendas", icone: "calendar-days" },
    {
      chave: "horarios-semana",
      titulo: "Horários da semana",
      icone: "calendar-range",
    },
    { chave: "financeiro", titulo: "Financeiro e Caixa", icone: "wallet" },
    {
      chave: "novo-agendamento",
      titulo: "Novo agendamento",
      icone: "plus-circle",
    },
    { chave: "clientes", titulo: "Clientes", icone: "users" },
    { chave: "servicos", titulo: "Serviços e Pacotes", icone: "briefcase" },
  ],
};

export const dashboardService = {
  async obterResumo(): Promise<DashboardResumo> {
    return resumoBaseDashboard;
  },
};
