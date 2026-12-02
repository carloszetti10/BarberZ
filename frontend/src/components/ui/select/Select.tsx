import * as React from "react";
import { cn } from "@/lib/utils";

export type SelectProps = React.SelectHTMLAttributes<HTMLSelectElement>;

export const Select = React.forwardRef<HTMLSelectElement, SelectProps>(
  ({ className, children, ...props }, ref) => (
    <select
      ref={ref}
      className={cn(
        "w-full min-h-[44px] rounded-lg border border-outline-variant dark:border-dark-border bg-surface-container-low dark:bg-dark-card-alt px-3 py-2 text-sm text-on-surface dark:text-dark-text focus:border-primary dark:focus:border-topbar-muted focus:outline-none transition-colors disabled:opacity-60",
        className
      )}
      {...props}
    >
      {children}
    </select>
  )
);
Select.displayName = "Select";
