"use client";

import { useEffect, useMemo, useRef, useState } from "react";
import { useRouter } from "next/navigation";
import {
  Calendar,
  Banknote,
  UserPlus,
  Plus,
  CalendarDays,
  CalendarRange,
  Wallet,
  PlusCircle,
  Users,
  Briefcase,
  type LucideIcon,
} from "lucide-react";
import { AppShell } from "@/components/layout/AppShell";
import { PageHeader } from "@/components/layout/PageHeader";
import { navigationGroups } from "@/components/layout/Navigation";
import { Button } from "@/components/ui/button/Button";
import { Loading } from "@/components/feedback/Loading";
import { ErrorState } from "@/components/feedback/ErrorState";
import { Toast } from "@/components/feedback/Toast";
import { useDashboard, type DashboardIconName } from "@/modules/dashboard";
import {
  temPermissao,
  useLogoutMutation,
  useSessaoAtual,
} from "@/modules/auth";

const iconMap: Record<DashboardIconName, LucideIcon> = {
  calendar: Calendar,
  banknote: Banknote,
  "user-plus": UserPlus,
  "calendar-days": CalendarDays,
  "calendar-range": CalendarRange,
  wallet: Wallet,
  "plus-circle": PlusCircle,
  users: Users,
  briefcase: Briefcase,
};

export default function HomePage() {
  const router = useRouter();
  const sessaoQuery = useSessaoAtual();
  const logoutMutation = useLogoutMutation();
  const { data, isLoading, isError, refetch } = useDashboard();
  const [activeKey, setActiveKey] = useState("inicio");
  const [toastVisible, setToastVisible] = useState(false);
  const [toastMessage, setToastMessage] = useState("");
  const timerRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  useEffect(() => {
    if (sessaoQuery.isError) {
      router.replace("/login");
    } else if (sessaoQuery.data?.ehAdmSistema) {
      router.replace("/admin");
    }
  }, [sessaoQuery.isError, sessaoQuery.data, router]);

  const filteredNavGroups = useMemo(() => {
    const usuarioSessao = sessaoQuery.data;
    if (!usuarioSessao) return navigationGroups;
    return navigationGroups
      .map((group) =>
        group.filter(
          (item) => !item.permissao || temPermissao(usuarioSessao, item.permissao)
        )
      )
      .filter((group) => group.length > 0);
  }, [sessaoQuery.data]);

  function showToast(message: string) {
    setToastMessage(message);
    setToastVisible(true);
    if (timerRef.current) clearTimeout(timerRef.current);
    timerRef.current = setTimeout(() => setToastVisible(false), 2200);
  }

  function handleSelect(key: string, label: string) {
    setActiveKey(key);
    const rotas: Record<string, string> = {
      usuarios: "/usuarios",
      clientes: "/clientes",
      colaboradores: "/profissionais",
      servicos: "/servicos",
      configuracoes: "/configuracoes",
    };
    if (rotas[key]) {
      router.push(rotas[key]);
      return;
    }
    if (key !== "inicio") {
      showToast(`Abrindo ${label}...`);
    }
  }

  async function handleLogout() {
    await logoutMutation.mutateAsync();
    router.replace("/login");
  }

  if (sessaoQuery.isLoading || isLoading || !sessaoQuery.data) {
    return (
      <div className="min-h-dvh flex items-center justify-center bg-background dark:bg-dark-bg">
        <Loading label="Carregando painel..." />
      </div>
    );
  }

  if (isError || !data) {
    return (
      <div className="min-h-dvh flex items-center justify-center bg-background dark:bg-dark-bg p-4">
        <ErrorState
          message="Não foi possível carregar os dados iniciais."
          onRetry={() => refetch()}
        />
      </div>
    );
  }

  const { indicadores, atalhos } = data;
  const usuario = sessaoQuery.data;
  const primeiroNome = usuario.nomeUsuario.split(" ")[0];

  return (
    <>
      <AppShell
        usuario={usuario}
        activeKey={activeKey}
        navGroups={filteredNavGroups}
        onSelectItem={handleSelect}
        onLogout={handleLogout}
      >
        <PageHeader title={`Bem-vindo(a) de volta, ${primeiroNome}!`} centered />

        {/* Resumo do dia (KPIs) */}
        <section
          aria-label="Dashboard superior"
          className="grid grid-cols-1 md:grid-cols-3 gap-4 items-stretch"
        >
          {indicadores.map((item) => {
            const Icon = iconMap[item.icone];
            return (
              <article
                key={item.titulo}
                className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4"
              >
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold tracking-[0.2px] text-on-surface-variant dark:text-dark-muted">
                    {item.titulo}
                  </span>
                  <Icon
                    className="h-5 w-5 text-primary dark:text-topbar-muted"
                    aria-hidden="true"
                  />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold tracking-[-0.25px] text-on-surface dark:text-dark-text tabular-nums">
                    {item.valor}
                  </span>
                  {item.detalhe && (
                    <span className="text-xs text-on-surface-variant dark:text-dark-muted tabular-nums">
                      {item.detalhe}
                    </span>
                  )}
                </div>
              </article>
            );
          })}
        </section>

        {/* Menu rápido do estabelecimento */}
        <section aria-label="Menu rápido" className="flex flex-col gap-4">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <h2 className="text-[18px] leading-6 font-semibold text-on-surface dark:text-dark-text">
              Menu rápido do estabelecimento
            </h2>
            <Button
              size="sm"
              onClick={() => handleSelect("novo-agendamento", "Novo agendamento")}
              className="shrink-0 px-4 py-2 text-xs"
            >
              <Plus className="h-[18px] w-[18px]" aria-hidden="true" />
              <span>Novo agendamento</span>
            </Button>
          </div>

          <div className="grid grid-cols-2 sm:grid-cols-3 gap-4 items-stretch">
            {atalhos.map((atalho) => {
              const Icon = iconMap[atalho.icone];
              return (
                <button
                  key={atalho.chave}
                  type="button"
                  onClick={() => handleSelect(atalho.chave, atalho.titulo)}
                  className="group flex min-h-[150px] sm:min-h-[180px] flex-col justify-between rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4 sm:p-6 shadow-sm hover:border-primary dark:hover:border-topbar-muted focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary transition-colors cursor-pointer"
                >
                  <div className="flex flex-1 w-full items-center justify-center py-2">
                    <Icon
                      strokeWidth={1.5}
                      className="h-9 w-9 sm:h-[42px] sm:w-[42px] text-primary dark:text-topbar-muted transition-transform duration-150 group-hover:scale-105"
                      aria-hidden="true"
                    />
                  </div>
                  <div className="w-full border-t border-outline-variant dark:border-dark-border pt-3 text-center">
                    <h3 className="text-[15px] leading-[22px] font-semibold text-on-surface dark:text-dark-text">
                      {atalho.titulo}
                    </h3>
                  </div>
                </button>
              );
            })}
          </div>
        </section>
      </AppShell>

      <Toast visible={toastVisible} message={toastMessage} />
    </>
  );
}
