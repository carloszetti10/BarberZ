import * as React from "react";
import { cn } from "@/lib/utils";

export interface FormErrorProps {
  message?: string;
  className?: string;
}

export function FormError({ message, className }: FormErrorProps) {
  if (!message) return null;
  return (
    <p
      role="alert"
      className={cn(
        "text-xs font-medium text-secondary dark:text-rose-300",
        className
      )}
    >
      {message}
    </p>
  );
}
