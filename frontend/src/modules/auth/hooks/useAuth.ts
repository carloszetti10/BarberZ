import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { authService } from "../services/authService";
import type { RequisicaoLogin, UsuarioAutenticado } from "../types/auth";

export const authQueryKeys = {
  sessao: ["auth", "eu"] as const,
};

export function useSessaoAtual() {
  return useQuery({
    queryKey: authQueryKeys.sessao,
    queryFn: () => authService.obterUsuarioAtual(),
    retry: false,
    staleTime: 60_000,
  });
}

export function useLoginMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (dados: RequisicaoLogin) => authService.login(dados),
    onSuccess: (resposta) => {
      if (resposta.loginConcluido && resposta.usuario) {
        queryClient.setQueryData(authQueryKeys.sessao, resposta.usuario);
      }
    },
  });
}

export function useLogoutMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: () => authService.logout(),
    onSuccess: () => {
      queryClient.removeQueries({ queryKey: authQueryKeys.sessao });
    },
  });
}

export function temPermissao(
  usuario: UsuarioAutenticado | null | undefined,
  codigoPermissao: string
): boolean {
  if (!usuario || usuario.ehAdmSistema) return false;
  return usuario.permissoes.includes(codigoPermissao);
}
