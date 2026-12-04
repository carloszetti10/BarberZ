"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  Scissors,
  LogIn,
  Building2,
  ArrowLeft,
  ChevronRight,
} from "lucide-react";
import { Button } from "@/components/ui/button/Button";
import { Input } from "@/components/ui/input/Input";
import { Checkbox } from "@/components/ui/checkbox/Checkbox";
import { Badge } from "@/components/ui/badge/Badge";
import { FormField } from "@/components/forms/FormField";
import { Alert } from "@/components/feedback/Alert";
import { ApiError } from "@/services/api/httpClient";
import {
  loginSchema,
  useLoginMutation,
  useSessaoAtual,
  type EmpresaDisponivelLogin,
  type LoginFormValues,
  type UsuarioAutenticado,
} from "@/modules/auth";

export default function LoginPage() {
  const router = useRouter();
  const sessaoQuery = useSessaoAtual();
  const loginMutation = useLoginMutation();

  const [erroApi, setErroApi] = useState<string | null>(null);
  const [empresasDisponiveis, setEmpresasDisponiveis] = useState<
    EmpresaDisponivelLogin[] | null
  >(null);
  const [credenciaisPendentes, setCredenciaisPendentes] =
    useState<LoginFormValues | null>(null);

  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "",
      senha: "",
      manterConectado: false,
    },
  });

  useEffect(() => {
    if (sessaoQuery.data) {
      redirecionarPorPerfil(sessaoQuery.data);
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [sessaoQuery.data]);

  function redirecionarPorPerfil(usuario: UsuarioAutenticado) {
    if (usuario.ehAdmSistema || usuario.papel === "AdmSistema") {
      router.replace("/admin");
      return;
    }
    router.replace("/");
  }

  async function onSubmit(values: LoginFormValues) {
    setErroApi(null);
    try {
      const resposta = await loginMutation.mutateAsync({
        email: values.email,
        senha: values.senha,
        manterConectado: Boolean(values.manterConectado),
      });

      if (resposta.requerSelecaoEmpresa) {
        setCredenciaisPendentes(values);
        setEmpresasDisponiveis(resposta.empresasDisponiveis);
        return;
      }

      if (resposta.loginConcluido && resposta.usuario) {
        redirecionarPorPerfil(resposta.usuario);
      }
    } catch (err) {
      if (err instanceof ApiError) {
        setErroApi(err.message);
      } else {
        setErroApi("Não foi possível conectar ao servidor.");
      }
    }
  }

  async function selecionarEmpresa(empresaId: number) {
    if (!credenciaisPendentes) return;
    setErroApi(null);

    try {
      const resposta = await loginMutation.mutateAsync({
        email: credenciaisPendentes.email,
        senha: credenciaisPendentes.senha,
        manterConectado: Boolean(credenciaisPendentes.manterConectado),
        empresaId,
      });

      if (resposta.loginConcluido && resposta.usuario) {
        redirecionarPorPerfil(resposta.usuario);
      }
    } catch (err) {
      if (err instanceof ApiError) {
        setErroApi(err.message);
      } else {
        setErroApi("Não foi possível concluir o acesso ao estabelecimento.");
      }
    }
  }

  function voltarParaCredenciais() {
    setEmpresasDisponiveis(null);
    setCredenciaisPendentes(null);
    setErroApi(null);
  }

  return (
    <main className="min-h-dvh flex items-center justify-center bg-background dark:bg-dark-bg px-4 py-10">
      <div className="w-full max-w-md rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-6 sm:p-8 shadow-sm">
        <div className="mb-6 flex flex-col items-center text-center gap-2">
          <div className="flex h-12 w-12 items-center justify-center rounded-xl bg-primary text-on-primary">
            <Scissors className="h-6 w-6" aria-hidden="true" />
          </div>
          <h1 className="text-xl font-bold text-on-surface dark:text-dark-text">
            Barber ERP
          </h1>
          <p className="text-sm text-on-surface-variant dark:text-dark-muted">
            {empresasDisponiveis
              ? "Selecione o estabelecimento para continuar"
              : "Acesse sua conta para gerenciar o estabelecimento"}
          </p>
        </div>

        {erroApi && (
          <div className="mb-4">
            <Alert variant="error" message={erroApi} />
          </div>
        )}

        {!empresasDisponiveis ? (
          <form
            onSubmit={form.handleSubmit(onSubmit)}
            className="flex flex-col gap-4"
            noValidate
          >
            <FormField
              id="login-email"
              label="E-mail"
              required
              error={form.formState.errors.email?.message}
            >
              <Input
                id="login-email"
                type="email"
                autoComplete="email"
                placeholder="seu@email.com.br"
                {...form.register("email")}
              />
            </FormField>

            <FormField
              id="login-senha"
              label="Senha"
              required
              error={form.formState.errors.senha?.message}
            >
              <Input
                id="login-senha"
                type="password"
                autoComplete="current-password"
                placeholder="Digite sua senha"
                {...form.register("senha")}
              />
            </FormField>

            <label className="flex items-center gap-2 text-sm text-on-surface-variant dark:text-dark-muted cursor-pointer select-none">
              <Checkbox {...form.register("manterConectado")} />
              <span>Manter conectado neste dispositivo</span>
            </label>

            <Button
              type="submit"
              disabled={loginMutation.isPending}
              className="mt-2 w-full justify-center"
            >
              <LogIn className="h-[18px] w-[18px]" aria-hidden="true" />
              <span>
                {loginMutation.isPending ? "Entrando..." : "Entrar"}
              </span>
            </Button>
          </form>
        ) : (
          <div className="flex flex-col gap-3">
            <div className="flex flex-col gap-2">
              {empresasDisponiveis.map((empresa) => (
                <button
                  key={empresa.empresaId}
                  type="button"
                  disabled={loginMutation.isPending}
                  onClick={() => selecionarEmpresa(empresa.empresaId)}
                  className="flex items-center justify-between gap-3 rounded-xl border border-outline-variant dark:border-dark-border bg-background dark:bg-dark-bg p-4 text-left hover:border-primary dark:hover:border-topbar-muted transition-colors cursor-pointer disabled:opacity-60"
                >
                  <div className="flex items-start gap-3 min-w-0">
                    <div className="mt-0.5 flex h-9 w-9 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary dark:text-topbar-muted">
                      <Building2 className="h-5 w-5" aria-hidden="true" />
                    </div>
                    <div className="min-w-0">
                      <p className="truncate text-sm font-semibold text-on-surface dark:text-dark-text">
                        {empresa.nomeEmpresa}
                      </p>
                      <div className="mt-1 flex flex-wrap gap-1">
                        {(empresa.perfis?.length ? empresa.perfis : [empresa.papel]).map(
                          (perfil) => (
                            <Badge key={perfil} variant="confirmed">
                              {perfil}
                            </Badge>
                          )
                        )}
                      </div>
                    </div>
                  </div>
                  <ChevronRight
                    className="h-4 w-4 shrink-0 text-on-surface-variant dark:text-dark-muted"
                    aria-hidden="true"
                  />
                </button>
              ))}
            </div>

            <Button
              type="button"
              variant="outline"
              onClick={voltarParaCredenciais}
              className="mt-2 w-full justify-center"
            >
              <ArrowLeft className="h-4 w-4" aria-hidden="true" />
              <span>Usar outro e-mail</span>
            </Button>
          </div>
        )}
      </div>
    </main>
  );
}
