import { apiFetch } from "@/services/api/httpClient";
import type { PaginatedResult } from "@/types/common";
import type {
  ItemExcecaoPermissao,
  Perfil,
  PermissaoEfetivaUsuario,
  PermissaoSistema,
  UsuarioBarbearia,
} from "../types/usuarios";
import type {
  AtualizarUsuarioFormValues,
  CriarUsuarioFormValues,
  PerfilFormValues,
} from "../schemas/usuarioSchema";

export const usuariosService = {
  async listarUsuarios(
    pagina = 1,
    tamanhoPagina = 20,
    busca = ""
  ): Promise<PaginatedResult<UsuarioBarbearia>> {
    const params = new URLSearchParams({
      pagina: String(pagina),
      tamanhoPagina: String(tamanhoPagina),
    });
    if (busca.trim()) params.set("busca", busca.trim());
    return apiFetch<PaginatedResult<UsuarioBarbearia>>(
      `/api/usuarios?${params.toString()}`
    );
  },

  async criarUsuario(dados: CriarUsuarioFormValues): Promise<UsuarioBarbearia> {
    return apiFetch<UsuarioBarbearia>("/api/usuarios", {
      method: "POST",
      body: JSON.stringify(dados),
    });
  },

  async atualizarUsuario(
    usuarioEmpresaId: number,
    dados: AtualizarUsuarioFormValues
  ): Promise<UsuarioBarbearia> {
    return apiFetch<UsuarioBarbearia>(`/api/usuarios/${usuarioEmpresaId}`, {
      method: "PUT",
      body: JSON.stringify(dados),
    });
  },

  async listarPerfis(
    pagina = 1,
    tamanhoPagina = 50,
    busca = ""
  ): Promise<PaginatedResult<Perfil>> {
    const params = new URLSearchParams({
      pagina: String(pagina),
      tamanhoPagina: String(tamanhoPagina),
    });
    if (busca.trim()) params.set("busca", busca.trim());
    return apiFetch<PaginatedResult<Perfil>>(
      `/api/perfis?${params.toString()}`
    );
  },

  async criarPerfil(dados: {
    nome: string;
    descricao?: string;
  }): Promise<Perfil> {
    return apiFetch<Perfil>("/api/perfis", {
      method: "POST",
      body: JSON.stringify(dados),
    });
  },

  async atualizarPerfil(
    perfilId: number,
    dados: PerfilFormValues
  ): Promise<Perfil> {
    return apiFetch<Perfil>(`/api/perfis/${perfilId}`, {
      method: "PUT",
      body: JSON.stringify(dados),
    });
  },

  async definirPermissoesPerfil(
    perfilId: number,
    codigosPermissoes: string[]
  ): Promise<void> {
    return apiFetch<void>(`/api/perfis/${perfilId}/permissoes`, {
      method: "PUT",
      body: JSON.stringify({ codigosPermissoes }),
    });
  },

  async listarCatalogoPermissoes(): Promise<PermissaoSistema[]> {
    return apiFetch<PermissaoSistema[]>("/api/permissoes");
  },

  async listarPermissoesUsuario(
    usuarioEmpresaId: number
  ): Promise<PermissaoEfetivaUsuario[]> {
    return apiFetch<PermissaoEfetivaUsuario[]>(
      `/api/usuarios/${usuarioEmpresaId}/permissoes`
    );
  },

  async salvarExcecoesUsuario(
    usuarioEmpresaId: number,
    excecoes: ItemExcecaoPermissao[]
  ): Promise<void> {
    return apiFetch<void>(`/api/usuarios/${usuarioEmpresaId}/permissoes`, {
      method: "PUT",
      body: JSON.stringify({ excecoes }),
    });
  },
};
