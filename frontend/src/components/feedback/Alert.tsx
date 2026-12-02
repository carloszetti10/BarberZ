import * as React from "react";
import { AlertCircle, CheckCircle2, Info, AlertTriangle } from "lucide-react";
import { cn } from "@/lib/utils";

type AlertVariant = "info" | "success" | "warning" | "error";

const variantStyles: Record<AlertVariant, string> = {
  info: "bg-primary-container dark:bg-dark-card-alt text-on-primary-container dark:text-dark-text border-outline-variant dark:border-dark-border",
  success:
    "bg-confirmed-container dark:bg-confirmed/20 text-on-confirmed-container dark:text-emerald-200 border-confirmed/30",
  warning:
    "bg-pending-container dark:bg-pending/20 text-on-pending-container dark:text-amber-200 border-pending/30",
  error:
    "bg-cancelled-container dark:bg-cancelled/30 text-on-cancelled-container dark:text-rose-200 border-cancelled/30",
};

const variantIcons: Record<AlertVariant, React.ElementType> = {
  info: Info,
  success: CheckCircle2,
  warning: AlertTriangle,
  error: AlertCircle,
};

export interface AlertProps {
  variant?: AlertVariant;
  title?: string;
  message: string;
  className?: string;
}

export function Alert({
  variant = "info",
  title,
  message,
  className,
}: AlertProps) {
  const Icon = variantIcons[variant];
  return (
    <div
      role="alert"
      className={cn(
        "flex items-start gap-3 rounded-lg border p-3 text-sm",
        variantStyles[variant],
        className
      )}
    >
      <Icon className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
      <div className="min-w-0">
        {title && <p className="font-semibold">{title}</p>}
        <p>{message}</p>
      </div>
    </div>
  );
}
