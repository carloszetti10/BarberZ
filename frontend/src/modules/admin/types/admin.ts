export type StatusEmpresa = "Ativa" | "Suspensa";

export type PlanoEmpresa = "Plano Essencial" | "Plano Pro" | "Multi-unidade";

export interface EmpresaMaster {
  id: string;
  nome: string;
  cnpj: string;
  cidade: string;
  responsavel: string;
  email: string;
  plano: PlanoEmpresa;
  status: StatusEmpresa;
  corPrimaria: string;
}

export type StatusUsuarioMaster = "Ativo" | "Inativo";

export interface UsuarioMasterItem {
  id: string;
  nome: string;
  email: string;
  empresa: string;
  perfil: string;
  status: StatusUsuarioMaster;
}

export interface PainelGerencialDados {
  empresas: EmpresaMaster[];
  usuarios: UsuarioMasterItem[];
  receitaMensal: string;
  acessosHoje: number;
}
