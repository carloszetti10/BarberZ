export interface UsuarioPerfilResumo {
  perfilId: number;
  nome: string;
  codigo?: string | null;
}

export interface UsuarioBarbearia {
  usuarioEmpresaId: number;
  usuarioId: number;
  nome: string;
  email: string;
  telefone?: string | null;
  perfis: UsuarioPerfilResumo[];
  ativo: boolean;
  exigeTrocaSenha: boolean;
  criadoEm: string;
}

export interface Perfil {
  id: number;
  nome: string;
  descricao?: string | null;
  codigo?: string | null;
  sistema: boolean;
  ativo: boolean;
  quantidadeUsuarios: number;
  codigosPermissoes: string[];
}

export interface PermissaoSistema {
  id: number;
  codigo: string;
  nome: string;
  modulo: string;
  descricao: string;
}

export type OrigemPermissao =
  | "Proprietario"
  | "Perfil"
  | "ExcecaoConcedida"
  | "ExcecaoNegada"
  | "Negada";

export interface PermissaoEfetivaUsuario {
  permissaoId: number;
  codigo: string;
  nome: string;
  modulo: string;
  descricao: string;
  concedida: boolean;
  origem: OrigemPermissao;
  perfis: string[];
  excecaoIndividual?: boolean | null;
  motivo?: string | null;
}

export interface ItemExcecaoPermissao {
  codigoPermissao: string;
  concedida: boolean | null;
  motivo?: string | null;
}
