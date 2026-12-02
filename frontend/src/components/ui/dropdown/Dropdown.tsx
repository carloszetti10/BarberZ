"use client";

import * as React from "react";
import { cn } from "@/lib/utils";

export interface DropdownProps {
  trigger: React.ReactNode;
  children: React.ReactNode;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  className?: string;
}

export function Dropdown({
  trigger,
  children,
  open,
  onOpenChange,
  className,
}: DropdownProps) {
  return (
    <div className="relative">
      <div onClick={() => onOpenChange(!open)}>{trigger}</div>
      {open && (
        <>
          <div
            className="fixed inset-0 z-40"
            aria-hidden="true"
            onClick={() => onOpenChange(false)}
          />
          <div
            role="menu"
            className={cn(
              "absolute right-0 top-11 z-50 w-72 overflow-hidden rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card shadow-lg",
              className
            )}
          >
            {children}
          </div>
        </>
      )}
    </div>
  );
}
