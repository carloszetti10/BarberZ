import type { DashboardResumo } from "../types/dashboard";

const dadosIniciaisDashboard: DashboardResumo = {
  usuario: {
    nomeUsuario: "Camila Duarte",
    email: "camila@barbeariadompedro.com.br",
    nomeEmpresa: "Barbearia Dom Pedro",
    papel: "Proprietario",
    corPrimaria: null, // Null mantém o azul padrão (#163A66); cada empresa pode definir sua corPrimaria.
  },
  indicadores: [
    {
      titulo: "Agendamentos de hoje",
      valor: "19",
      icone: "calendar",
    },
    {
      titulo: "Faturamento do dia",
      valor: "R$ 1.485,00",
      detalhe: "12 comandas",
      icone: "banknote",
    },
    {
      titulo: "Clientes novos na semana",
      valor: "8",
      detalhe: "3 retornos",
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
    { chave: "servicos", titulo: "Serviços e Combos", icone: "scissors" },
  ],
};

export const dashboardService = {
  async obterResumo(): Promise<DashboardResumo> {
    // Quando houver endpoint de dashboard na API, substituir por apiFetch<DashboardResumo>(...).
    return dadosIniciaisDashboard;
  },
};
