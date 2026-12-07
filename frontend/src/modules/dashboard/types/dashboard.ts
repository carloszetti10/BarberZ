export type DashboardIconName =
  | "calendar"
  | "banknote"
  | "user-plus"
  | "calendar-days"
  | "calendar-range"
  | "wallet"
  | "plus-circle"
  | "users"
  | "briefcase";

export interface IndicadorResumo {
  titulo: string;
  valor: string;
  detalhe?: string;
  icone: DashboardIconName;
}

export interface AtalhoMenuRapido {
  chave: string;
  titulo: string;
  icone: DashboardIconName;
}

export interface DashboardResumo {
  indicadores: IndicadorResumo[];
  atalhos: AtalhoMenuRapido[];
}
