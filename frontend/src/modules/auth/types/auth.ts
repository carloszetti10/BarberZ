export interface RequisicaoLogin {
  email: string;
  senha: string;
  empresaId?: number | null;
  manterConectado?: boolean;
}

export interface EmpresaDisponivelLogin {
  empresaId: number;
  nomeEmpresa: string;
  papel: string;
  perfis: string[];
}

export interface UsuarioAutenticado {
  usuarioId: number;
  nomeUsuario: string;
  email: string;
  empresaId?: number | null;
  nomeEmpresa: string;
  corPrimaria?: string | null;
  papel: string;
  ehAdmSistema: boolean;
  exigeTrocaSenha: boolean;
  perfis: string[];
  permissoes: string[];
}

export interface RespostaLogin {
  loginConcluido: boolean;
  requerSelecaoEmpresa: boolean;
  empresasDisponiveis: EmpresaDisponivelLogin[];
  usuario?: UsuarioAutenticado | null;
}
