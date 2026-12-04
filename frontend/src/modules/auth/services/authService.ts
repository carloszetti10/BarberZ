import { apiFetch } from "@/services/api/httpClient";
import type {
  RequisicaoLogin,
  RespostaLogin,
  UsuarioAutenticado,
} from "../types/auth";

export const authService = {
  async login(dados: RequisicaoLogin): Promise<RespostaLogin> {
    return apiFetch<RespostaLogin>("/api/autenticacao/login", {
      method: "POST",
      body: JSON.stringify(dados),
    });
  },

  async logout(): Promise<void> {
    return apiFetch<void>("/api/autenticacao/logout", {
      method: "POST",
    });
  },

  async obterUsuarioAtual(): Promise<UsuarioAutenticado> {
    return apiFetch<UsuarioAutenticado>("/api/autenticacao/eu");
  },
};
