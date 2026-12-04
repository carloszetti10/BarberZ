import { apiFetch } from "@/services/api/httpClient";
import type {
  EmpresaMaster,
  PainelGerencialDados,
  UsuarioMasterItem,
} from "../types/admin";
import type {
  EmpresaMasterFormValues,
  UsuarioMasterFormValues,
} from "../schemas/adminSchema";

export const adminService = {
  async obterPainel(): Promise<PainelGerencialDados> {
    return apiFetch<PainelGerencialDados>("/api/admin/painel");
  },

  async salvarEmpresa(valores: EmpresaMasterFormValues): Promise<EmpresaMaster> {
    const payload = {
      nome: valores.nome,
      slug: valores.slug?.trim() || undefined,
      fusoHorario: valores.fusoHorario,
      ativa: valores.ativa,
      corPrimaria: valores.corPrimaria.toUpperCase(),
      responsavelNome: valores.responsavelNome?.trim() || undefined,
      responsavelEmail: valores.responsavelEmail?.trim() || undefined,
      responsavelTelefone: valores.responsavelTelefone?.trim() || undefined,
      senhaProvisoria: valores.senhaProvisoria?.trim() || undefined,
    };

    if (valores.id) {
      return apiFetch<EmpresaMaster>(`/api/admin/empresas/${valores.id}`, {
        method: "PUT",
        body: JSON.stringify(payload),
      });
    }

    return apiFetch<EmpresaMaster>("/api/admin/empresas", {
      method: "POST",
      body: JSON.stringify(payload),
    });
  },

  async excluirEmpresa(id: number): Promise<void> {
    return apiFetch<void>(`/api/admin/empresas/${id}`, {
      method: "DELETE",
    });
  },

  async criarUsuario(
    valores: UsuarioMasterFormValues
  ): Promise<UsuarioMasterItem> {
    return apiFetch<UsuarioMasterItem>("/api/admin/usuarios", {
      method: "POST",
      body: JSON.stringify({
        empresaId: valores.empresaId,
        nome: valores.nome,
        email: valores.email,
        telefone: valores.telefone?.trim() || undefined,
        senhaProvisoria: valores.senhaProvisoria,
        codigoPerfil: valores.codigoPerfil,
        ativo: valores.ativo,
      }),
    });
  },
};
