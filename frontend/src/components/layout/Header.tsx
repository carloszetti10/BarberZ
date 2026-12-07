"use client";

import * as React from "react";
import { useState } from "react";
import {
  Menu,
  PanelLeftClose,
  PanelLeftOpen,
  CalendarCheck,
  HelpCircle,
  Bell,
  Moon,
  Sun,
  LogOut,
} from "lucide-react";
import { useTheme } from "@/components/providers/AppProviders";
import { Dropdown } from "@/components/ui/dropdown/Dropdown";
import type { UsuarioSessao } from "@/types/common";

export interface HeaderProps {
  usuario: UsuarioSessao;
  initials: string;
  badge?: string;
  showHelp?: boolean;
  isSidebarCollapsed: boolean;
  onOpenMobileSidebar: () => void;
  onToggleSidebarCollapse: () => void;
  onAction?: (label: string) => void;
  onLogout?: () => void;
}

export function Header({
  usuario,
  initials,
  badge,
  showHelp = true,
  isSidebarCollapsed,
  onOpenMobileSidebar,
  onToggleSidebarCollapse,
  onAction,
  onLogout,
}: HeaderProps) {
  const { isDark, toggleTheme } = useTheme();
  const [accountOpen, setAccountOpen] = useState(false);

  return (
    <header className="sticky top-0 z-30 flex h-12 items-center justify-between gap-4 bg-topbar px-4 lg:px-6 text-on-topbar">
      <div className="flex items-center gap-2 min-w-0">
        <button
          type="button"
          aria-label="Abrir menu"
          onClick={onOpenMobileSidebar}
          className="lg:hidden inline-flex h-8 w-8 items-center justify-center rounded-lg text-on-topbar hover:bg-primary transition-colors cursor-pointer"
        >
          <Menu className="h-5 w-5" aria-hidden="true" />
        </button>

        <button
          type="button"
          aria-label={
            isSidebarCollapsed ? "Expandir menu lateral" : "Recolher menu lateral"
          }
          aria-expanded={!isSidebarCollapsed}
          onClick={onToggleSidebarCollapse}
          className="hidden lg:inline-flex h-8 w-8 items-center justify-center rounded-lg text-on-topbar hover:bg-primary transition-colors cursor-pointer"
        >
          {isSidebarCollapsed ? (
            <PanelLeftOpen className="h-5 w-5" aria-hidden="true" />
          ) : (
            <PanelLeftClose className="h-5 w-5" aria-hidden="true" />
          )}
        </button>

        <div className="flex items-center gap-2 min-w-0">
          <CalendarCheck className="h-[22px] w-[22px] shrink-0 text-on-topbar" aria-hidden="true" />
          <span className="truncate text-[18px] font-semibold leading-none text-on-topbar">
            Agenda ERP
          </span>
          {badge && (
            <span className="hidden sm:inline-block rounded bg-primary px-2 py-0.5 text-xs font-medium text-on-primary">
              {badge}
            </span>
          )}
        </div>
      </div>

      <div className="flex items-center gap-2 shrink-0">
        {showHelp && (
          <button
            type="button"
            aria-label="Ajuda"
            onClick={() => onAction?.("Central de ajuda")}
            className="inline-flex h-8 w-8 items-center justify-center rounded-full text-topbar-muted hover:bg-primary hover:text-on-topbar transition-colors cursor-pointer"
          >
            <HelpCircle className="h-[18px] w-[18px]" aria-hidden="true" />
          </button>
        )}

        <button
          type="button"
          aria-label="Notificações"
          onClick={() => onAction?.("Notificações")}
          className="relative inline-flex h-8 w-8 items-center justify-center rounded-full text-topbar-muted hover:bg-primary hover:text-on-topbar transition-colors cursor-pointer"
        >
          <Bell className="h-[18px] w-[18px]" aria-hidden="true" />
          <span
            role="status"
            aria-label="Novas notificações"
            className="absolute top-1.5 right-1.5 h-2 w-2 rounded-full bg-secondary"
          />
        </button>

        <button
          type="button"
          aria-label="Alternar tema claro e escuro"
          aria-pressed={isDark}
          onClick={toggleTheme}
          className="inline-flex h-8 w-8 items-center justify-center rounded-full text-topbar-muted hover:bg-primary hover:text-on-topbar transition-colors cursor-pointer"
        >
          {isDark ? (
            <Sun className="h-[18px] w-[18px]" aria-hidden="true" />
          ) : (
            <Moon className="h-[18px] w-[18px]" aria-hidden="true" />
          )}
        </button>

        <Dropdown
          open={accountOpen}
          onOpenChange={setAccountOpen}
          trigger={
            <button
              type="button"
              aria-label="Menu da conta"
              aria-expanded={accountOpen}
              className="flex h-8 w-8 shrink-0 items-center justify-center rounded-full border border-topbar-muted bg-primary text-xs font-semibold text-on-primary cursor-pointer"
            >
              {initials}
            </button>
          }
        >
          <div className="flex items-center gap-2 border-b border-outline-variant dark:border-dark-border p-4">
            <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-primary text-xs font-semibold text-on-primary">
              {initials}
            </div>
            <div className="min-w-0">
              <p className="truncate text-[13px] font-semibold text-on-surface dark:text-dark-text">
                {usuario.nomeUsuario}
              </p>
              <p className="truncate text-xs text-on-surface-variant dark:text-dark-muted">
                {usuario.email}
              </p>
              <p className="truncate text-xs text-on-surface-variant dark:text-dark-muted">
                {usuario.nomeEmpresa} · {usuario.papel}
              </p>
            </div>
          </div>
          {onLogout && (
            <div className="p-2">
              <button
                type="button"
                onClick={() => {
                  setAccountOpen(false);
                  onLogout();
                }}
                className="flex w-full items-center gap-2 rounded-lg px-3 py-2 text-xs font-medium text-on-surface dark:text-dark-text hover:bg-surface-container dark:hover:bg-dark-border transition-colors cursor-pointer"
              >
                <LogOut className="h-4 w-4" aria-hidden="true" />
                <span>Sair da conta</span>
              </button>
            </div>
          )}
        </Dropdown>
      </div>
    </header>
  );
}
