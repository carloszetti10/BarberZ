"use client";

import * as React from "react";
import { X } from "lucide-react";
import { cn } from "@/lib/utils";

export interface DialogProps {
  open: boolean;
  onClose: () => void;
  title: string;
  subtitle?: string;
  children: React.ReactNode;
  className?: string;
}

export function Dialog({
  open,
  onClose,
  title,
  subtitle,
  children,
  className,
}: DialogProps) {
  if (!open) return null;

  return (
    <div
      role="dialog"
      aria-modal="true"
      aria-labelledby="dialog-title"
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/70 p-4 backdrop-blur-sm"
      onClick={onClose}
    >
      <div
        className={cn(
          "flex max-h-[90dvh] w-full max-w-2xl flex-col overflow-hidden rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card shadow-xl",
          className
        )}
        onClick={(e) => e.stopPropagation()}
      >
        <header className="flex shrink-0 items-center justify-between gap-3 border-b border-outline-variant dark:border-dark-border px-6 py-4">
          <div className="min-w-0">
            <h2
              id="dialog-title"
              className="truncate text-lg font-semibold text-on-surface dark:text-dark-text"
            >
              {title}
            </h2>
            {subtitle && (
              <p className="truncate text-xs text-on-surface-variant dark:text-dark-muted">
                {subtitle}
              </p>
            )}
          </div>
          <button
            type="button"
            aria-label="Fechar janela"
            onClick={onClose}
            className="inline-flex h-11 w-11 shrink-0 items-center justify-center rounded-lg border border-outline-variant dark:border-dark-border bg-surface-container-low dark:bg-dark-card-alt text-on-surface dark:text-dark-text hover:border-primary dark:hover:border-topbar-muted transition-colors cursor-pointer"
          >
            <X className="h-5 w-5" aria-hidden="true" />
          </button>
        </header>
        <div className="flex-1 overflow-y-auto p-6">{children}</div>
      </div>
    </div>
  );
}
