"use client";

import { Zap } from "lucide-react";

export interface ToastProps {
  visible: boolean;
  message: string;
}

export function Toast({ visible, message }: ToastProps) {
  if (!visible) return null;

  return (
    <div
      role="status"
      aria-live="polite"
      className="fixed bottom-4 right-4 left-4 sm:left-auto sm:bottom-6 sm:right-6 z-50 flex items-center gap-2 rounded-lg bg-topbar px-4 py-3 text-on-topbar shadow-lg"
    >
      <Zap className="h-[18px] w-[18px] shrink-0 text-topbar-muted" aria-hidden="true" />
      <span className="text-xs font-semibold tracking-wide">{message}</span>
    </div>
  );
}
