import type { UsuarioSessao } from "@/types/common";

export type DashboardIconName =
  | "calendar"
  | "banknote"
  | "user-plus"
  | "calendar-days"
  | "calendar-range"
  | "wallet"
  | "plus-circle"
  | "users"
  | "scissors";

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
  usuario: UsuarioSessao;
  indicadores: IndicadorResumo[];
  atalhos: AtalhoMenuRapido[];
}
