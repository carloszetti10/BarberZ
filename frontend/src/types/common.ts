export interface UsuarioSessao {
  nomeUsuario: string;
  email: string;
  nomeEmpresa: string;
  papel: string;
  corPrimaria?: string | null;
}

export interface PaginatedResult<T> {
  itens: T[];
  pagina: number;
  tamanhoPagina: number;
  totalItens: number;
  totalPaginas: number;
}
