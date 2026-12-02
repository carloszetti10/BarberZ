"use client";

import * as React from "react";
import { ChevronDown, Shield } from "lucide-react";
import { cn } from "@/lib/utils";
import { navigationGroups, type NavItem } from "./Navigation";
import type { UsuarioSessao } from "@/types/common";

export interface SidebarProps {
  usuario: UsuarioSessao;
  initials: string;
  activeKey: string;
  navGroups?: NavItem[][];
  isMaster?: boolean;
  mobileOpen: boolean;
  collapsed: boolean;
  onCloseMobile: () => void;
  onSelectItem: (key: string, label: string) => void;
}

export function Sidebar({
  usuario,
  initials,
  activeKey,
  navGroups = navigationGroups,
  isMaster = false,
  mobileOpen,
  collapsed,
  onCloseMobile,
  onSelectItem,
}: SidebarProps) {
  return (
    <>
      {mobileOpen && (
        <div
          className="fixed inset-0 z-30 bg-topbar/50 lg:hidden"
          aria-hidden="true"
          onClick={onCloseMobile}
        />
      )}

      <aside
        aria-label="Menu lateral"
        className={cn(
          "fixed inset-y-0 left-0 z-40 flex shrink-0 flex-col justify-between overflow-y-auto border-r border-outline-variant dark:border-dark-border bg-sidebar dark:bg-dark-card transition-all duration-200 lg:sticky lg:top-12 lg:z-20 lg:h-[calc(100dvh-3rem)] lg:translate-x-0",
          collapsed ? "w-64 lg:w-16" : "w-64",
          mobileOpen ? "translate-x-0 shadow-xl" : "-translate-x-full"
        )}
      >
        <div
          className={cn(
            "flex flex-col gap-4 p-4",
            collapsed && "lg:p-2"
          )}
        >
          {/* Seletor da conta / barbearia */}
          <div
            className={cn(
              "flex items-center justify-between gap-2 rounded-lg px-2 py-2 hover:bg-sidebar-hover dark:hover:bg-dark-card-alt cursor-pointer transition-colors",
              collapsed && "lg:justify-center lg:px-0"
            )}
          >
            <div className="flex items-center gap-2 min-w-0">
              <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-primary text-xs font-semibold text-on-primary">
                {initials}
              </div>
              <div className={cn("flex flex-col min-w-0", collapsed && "lg:hidden")}>
                <span className="truncate text-[13px] font-semibold text-on-sidebar dark:text-dark-text">
                  {usuario.nomeUsuario}
                </span>
                <span className="truncate text-xs text-sidebar-muted dark:text-dark-muted">
                  {usuario.nomeEmpresa}
                </span>
              </div>
            </div>
            {isMaster ? (
              <Shield
                className={cn(
                  "h-[18px] w-[18px] shrink-0 text-sidebar-muted dark:text-dark-muted",
                  collapsed && "lg:hidden"
                )}
                aria-hidden="true"
              />
            ) : (
              <ChevronDown
                className={cn(
                  "h-[18px] w-[18px] shrink-0 text-sidebar-muted dark:text-dark-muted",
                  collapsed && "lg:hidden"
                )}
                aria-hidden="true"
              />
            )}
          </div>

          <nav aria-label="Menu principal" className="flex flex-col gap-1">
            {navGroups.map((group, groupIndex) => (
              <React.Fragment key={groupIndex}>
                {groupIndex > 0 && (
                  <div className="my-2 border-t border-outline-variant dark:border-dark-border" />
                )}
                {group.map((item) => {
                  const Icon = item.icon;
                  const isActive = activeKey === item.key;

                  return (
                    <button
                      key={item.key}
                      type="button"
                      title={item.label}
                      aria-current={isActive ? "page" : undefined}
                      onClick={() => {
                        onSelectItem(item.key, item.label);
                        onCloseMobile();
                      }}
                      className={cn(
                        "flex min-h-[44px] w-full items-center gap-2 rounded-lg px-3 py-2 text-left transition-colors duration-150 cursor-pointer",
                        collapsed && "lg:justify-center lg:px-0",
                        isActive
                          ? "bg-primary-container dark:bg-dark-card-alt text-on-primary-container dark:text-dark-text"
                          : "text-sidebar-muted dark:text-dark-muted hover:bg-sidebar-hover dark:hover:bg-dark-card-alt hover:text-on-sidebar dark:hover:text-dark-text"
                      )}
                    >
                      <Icon className="h-[18px] w-[18px] shrink-0" aria-hidden="true" />
                      <span
                        className={cn(
                          "truncate text-sm",
                          item.emphasize ? "font-semibold" : "font-normal",
                          collapsed && "lg:hidden"
                        )}
                      >
                        {item.label}
                      </span>
                    </button>
                  );
                })}
              </React.Fragment>
            ))}
          </nav>
        </div>

        <div className="border-t border-outline-variant dark:border-dark-border p-4 lg:hidden">
          <button
            type="button"
            onClick={onCloseMobile}
            className="w-full min-h-[44px] rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card-alt py-2 text-xs font-semibold text-on-surface dark:text-dark-text cursor-pointer"
          >
            Fechar menu
          </button>
        </div>
      </aside>
    </>
  );
}
