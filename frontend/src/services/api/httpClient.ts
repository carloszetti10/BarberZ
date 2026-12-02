import { siteConfig } from "@/config/site";

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number
  ) {
    super(message);
    this.name = "ApiError";
  }
}

/**
 * Cliente HTTP centralizado com envio automático de cookies HttpOnly e cabeçalho CSRF.
 */
export async function apiFetch<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers);
  headers.set("X-Requested-With", "BarberERP");

  if (init.body && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  const response = await fetch(`${siteConfig.apiBaseUrl}${path}`, {
    ...init,
    headers,
    credentials: "include",
  });

  if (!response.ok) {
    let message = "Não foi possível concluir a operação.";
    try {
      const problem = (await response.json()) as { detail?: string; title?: string };
      if (problem.detail) message = problem.detail;
      else if (problem.title) message = problem.title;
    } catch {
      // Ignora corpo não-JSON.
    }
    throw new ApiError(message, response.status);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}
