export type ModoAcessoCliente = "auto_cadastro" | "somente_cadastrados";

export interface EstabelecimentoPublico {
  id: number;
  slug: string;
  nome: string;
  enderecoResumido: string;
  whatsapp: string;
  corPrimaria?: string | null;
  politicaCancelamento: string;
  modoAcessoCliente: ModoAcessoCliente;
}

export interface ClientePublico {
  id: number;
  nome: string;
  celular: string;
  email?: string;
}

export interface ColaboradorPublico {
  id: number;
  nome: string;
  especialidade: string;
  iniciais: string;
  fotoUrl?: string | null;
}

export interface ServicoPublico {
  id: number;
  nome: string;
  descricaoCurta: string;
  duracaoMinutos: number;
  precoCentavos: number;
}

export type PeriodoHorario = "Manhã" | "Tarde" | "Noite";

export interface HorarioDisponivel {
  hora: string;
  periodo: PeriodoHorario;
  disponivel: boolean;
}

export interface DiaAgenda {
  dataIso: string;
  diaSemana: string;
  numeroDia: string;
  mesAbreviado: string;
  ehHoje: boolean;
  temVagas: boolean;
  horarios: HorarioDisponivel[];
}

export interface AgendamentoConfirmado {
  codigo: string;
  estabelecimento: EstabelecimentoPublico;
  colaborador: ColaboradorPublico;
  servicos: ServicoPublico[];
  dataIso: string;
  horario: string;
  duracaoTotalMinutos: number;
  valorTotalCentavos: number;
  clienteNome: string;
  clienteCelular: string;
  observacao?: string;
}

export type ResultadoAcessoCliente =
  | { status: "autenticado"; cliente: ClientePublico }
  | { status: "requer_confirmacao_senha" }
  | { status: "erro"; mensagem: string };
