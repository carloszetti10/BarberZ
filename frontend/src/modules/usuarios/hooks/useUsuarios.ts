import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { usuariosService } from "../services/usuariosService";
import type {
  AtualizarUsuarioFormValues,
  CriarUsuarioFormValues,
  PerfilFormValues,
} from "../schemas/usuarioSchema";
import type { ItemExcecaoPermissao } from "../types/usuarios";

export const usuariosQueryKeys = {
  lista: (pagina: number, busca: string) =>
    ["usuarios", "lista", pagina, busca] as const,
  perfis: ["usuarios", "perfis"] as const,
  catalogo: ["usuarios", "catalogo-permissoes"] as const,
  permissoesUsuario: (usuarioEmpresaId: number) =>
    ["usuarios", "permissoes", usuarioEmpresaId] as const,
};

export function useUsuariosLista(pagina: number, busca: string, enabled = true) {
  return useQuery({
    queryKey: usuariosQueryKeys.lista(pagina, busca),
    queryFn: () => usuariosService.listarUsuarios(pagina, 20, busca),
    enabled,
  });
}

export function usePerfisLista(enabled = true) {
  return useQuery({
    queryKey: usuariosQueryKeys.perfis,
    queryFn: () => usuariosService.listarPerfis(1, 50),
    enabled,
  });
}

export function useCatalogoPermissoes(enabled = true) {
  return useQuery({
    queryKey: usuariosQueryKeys.catalogo,
    queryFn: () => usuariosService.listarCatalogoPermissoes(),
    enabled,
  });
}

export function usePermissoesUsuario(
  usuarioEmpresaId: number | null,
  enabled = true
) {
  return useQuery({
    queryKey: usuariosQueryKeys.permissoesUsuario(usuarioEmpresaId ?? 0),
    queryFn: () => usuariosService.listarPermissoesUsuario(usuarioEmpresaId!),
    enabled: enabled && usuarioEmpresaId !== null,
  });
}

export function useUsuariosMutations() {
  const queryClient = useQueryClient();

  const criarUsuario = useMutation({
    mutationFn: (dados: CriarUsuarioFormValues) =>
      usuariosService.criarUsuario(dados),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["usuarios"] });
    },
  });

  const atualizarUsuario = useMutation({
    mutationFn: ({
      usuarioEmpresaId,
      dados,
    }: {
      usuarioEmpresaId: number;
      dados: AtualizarUsuarioFormValues;
    }) => usuariosService.atualizarUsuario(usuarioEmpresaId, dados),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["usuarios"] });
    },
  });

  const criarPerfil = useMutation({
    mutationFn: (dados: { nome: string; descricao?: string }) =>
      usuariosService.criarPerfil(dados),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: usuariosQueryKeys.perfis });
    },
  });

  const atualizarPerfil = useMutation({
    mutationFn: ({
      perfilId,
      dados,
    }: {
      perfilId: number;
      dados: PerfilFormValues;
    }) => usuariosService.atualizarPerfil(perfilId, dados),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: usuariosQueryKeys.perfis });
    },
  });

  const definirPermissoesPerfil = useMutation({
    mutationFn: ({
      perfilId,
      codigosPermissoes,
    }: {
      perfilId: number;
      codigosPermissoes: string[];
    }) => usuariosService.definirPermissoesPerfil(perfilId, codigosPermissoes),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["usuarios"] });
    },
  });

  const salvarExcecoesUsuario = useMutation({
    mutationFn: ({
      usuarioEmpresaId,
      excecoes,
    }: {
      usuarioEmpresaId: number;
      excecoes: ItemExcecaoPermissao[];
    }) => usuariosService.salvarExcecoesUsuario(usuarioEmpresaId, excecoes),
    onSuccess: (_, vars) => {
      queryClient.invalidateQueries({
        queryKey: usuariosQueryKeys.permissoesUsuario(vars.usuarioEmpresaId),
      });
    },
  });

  return {
    criarUsuario,
    atualizarUsuario,
    criarPerfil,
    atualizarPerfil,
    definirPermissoesPerfil,
    salvarExcecoesUsuario,
  };
}
