"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { adminService } from "../services/adminService";
import type {
  EmpresaMasterFormValues,
  UsuarioMasterFormValues,
} from "../schemas/adminSchema";

export const adminQueryKey = ["admin", "painel"] as const;

export function useAdminPanel() {
  const queryClient = useQueryClient();

  const painelQuery = useQuery({
    queryKey: adminQueryKey,
    queryFn: () => adminService.obterPainel(),
  });

  const salvarEmpresaMutation = useMutation({
    mutationFn: (valores: EmpresaMasterFormValues) =>
      adminService.salvarEmpresa(valores),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminQueryKey });
    },
  });

  const excluirEmpresaMutation = useMutation({
    mutationFn: (id: number) => adminService.excluirEmpresa(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminQueryKey });
    },
  });

  const criarUsuarioMutation = useMutation({
    mutationFn: (valores: UsuarioMasterFormValues) =>
      adminService.criarUsuario(valores),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminQueryKey });
    },
  });

  return {
    painelQuery,
    salvarEmpresaMutation,
    excluirEmpresaMutation,
    criarUsuarioMutation,
  };
}
