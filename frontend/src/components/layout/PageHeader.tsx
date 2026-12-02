import * as React from "react";
import { cn } from "@/lib/utils";

export interface PageHeaderProps {
  title: string;
  subtitle?: string;
  actions?: React.ReactNode;
  centered?: boolean;
  className?: string;
}

export function PageHeader({
  title,
  subtitle,
  actions,
  centered = false,
  className,
}: PageHeaderProps) {
  if (centered) {
    return (
      <div className={cn("pt-2 pb-1 text-center", className)}>
        <h1 className="text-[28px] leading-9 font-bold tracking-[-0.25px] text-on-surface dark:text-dark-text">
          {title}
        </h1>
        {subtitle && (
          <p className="mt-1 text-sm text-on-surface-variant dark:text-dark-muted">
            {subtitle}
          </p>
        )}
      </div>
    );
  }

  return (
    <div
      className={cn(
        "flex flex-wrap items-center justify-between gap-2",
        className
      )}
    >
      <div className="min-w-0">
        <h1 className="text-[28px] leading-9 font-bold tracking-[-0.25px] text-on-surface dark:text-dark-text">
          {title}
        </h1>
        {subtitle && (
          <p className="text-sm text-on-surface-variant dark:text-dark-muted">
            {subtitle}
          </p>
        )}
      </div>
      {actions && <div className="shrink-0">{actions}</div>}
    </div>
  );
}
