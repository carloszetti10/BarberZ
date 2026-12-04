"use client";

import * as React from "react";
import { useEffect, useState } from "react";
import { Header } from "./Header";
import { Sidebar } from "./Sidebar";
import { PageContainer } from "./PageContainer";
import { useTheme } from "@/components/providers/AppProviders";
import type { NavItem } from "./Navigation";
import type { UsuarioSessao } from "@/types/common";

export interface AppShellProps {
  usuario: UsuarioSessao;
  activeKey?: string;
  badge?: string;
  showHelp?: boolean;
  isMaster?: boolean;
  navGroups?: NavItem[][];
  onSelectItem?: (key: string, label: string) => void;
  onLogout?: () => void;
  children: React.ReactNode;
}

function getInitials(name: string): string {
  const parts = name.trim().split(/\s+/).filter(Boolean);
  if (parts.length === 0) return "BE";
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
  return `${parts[0][0]}${parts[parts.length - 1][0]}`.toUpperCase();
}

export function AppShell({
  usuario,
  activeKey = "inicio",
  badge,
  showHelp = true,
  isMaster = false,
  navGroups,
  onSelectItem,
  onLogout,
  children,
}: AppShellProps) {
  const [mobileOpen, setMobileOpen] = useState(false);
  const [collapsed, setCollapsed] = useState(false);
  const { setCorPrimaria } = useTheme();
  const initials = getInitials(usuario.nomeUsuario);

  useEffect(() => {
    setCorPrimaria(isMaster ? null : usuario.corPrimaria ?? null);
  }, [isMaster, usuario.corPrimaria, setCorPrimaria]);

  return (
    <div className="min-h-dvh flex flex-col bg-background dark:bg-dark-bg text-on-background dark:text-dark-text">
      <Header
        usuario={usuario}
        initials={initials}
        badge={badge}
        showHelp={showHelp}
        isSidebarCollapsed={collapsed}
        onOpenMobileSidebar={() => setMobileOpen(true)}
        onToggleSidebarCollapse={() => setCollapsed((prev) => !prev)}
        onAction={(label) => onSelectItem?.(label.toLowerCase(), label)}
        onLogout={onLogout}
      />

      <div className="flex flex-1 min-w-0">
        <Sidebar
          usuario={usuario}
          initials={initials}
          activeKey={activeKey}
          navGroups={navGroups}
          isMaster={isMaster}
          mobileOpen={mobileOpen}
          collapsed={collapsed}
          onCloseMobile={() => setMobileOpen(false)}
          onSelectItem={(key, label) => onSelectItem?.(key, label)}
        />

        <PageContainer>{children}</PageContainer>
      </div>
    </div>
  );
}
