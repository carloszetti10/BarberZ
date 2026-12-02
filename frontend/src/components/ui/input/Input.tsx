import * as React from "react";
import { cn } from "@/lib/utils";

export type InputProps = React.InputHTMLAttributes<HTMLInputElement>;

export const Input = React.forwardRef<HTMLInputElement, InputProps>(
  ({ className, type = "text", ...props }, ref) => (
    <input
      ref={ref}
      type={type}
      className={cn(
        "w-full min-h-[44px] rounded-lg border border-outline-variant dark:border-dark-border bg-surface-container-low dark:bg-dark-card-alt px-3 py-2 text-sm text-on-surface dark:text-dark-text placeholder:text-on-surface-variant dark:placeholder:text-dark-muted focus:border-primary dark:focus:border-topbar-muted focus:outline-none transition-colors disabled:opacity-60",
        className
      )}
      {...props}
    />
  )
);
Input.displayName = "Input";
