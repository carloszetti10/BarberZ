export interface EmpresaMaster {
  id: number;
  nome: string;
  slug: string;
  fusoHorario: string;
  ativa: boolean;
  corPrimaria?: string | null;
  planoId?: number | null;
  dataVencimento?: string | null;
  criadoEm: string;
  responsavelNome?: string | null;
  responsavelEmail?: string | null;
  totalUsuarios: number;
}

export interface UsuarioMasterItem {
  usuarioEmpresaId: number;
  usuarioId: number;
  empresaId: number;
  nome: string;
  email: string;
  telefone?: string | null;
  empresa: string;
  perfil: string;
  ativo: boolean;
}

export interface PainelGerencialDados {
  empresas: EmpresaMaster[];
  usuarios: UsuarioMasterItem[];
  totalEmpresas: number;
  empresasAtivas: number;
  totalUsuarios: number;
}
