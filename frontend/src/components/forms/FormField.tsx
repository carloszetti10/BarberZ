import * as React from "react";
import { cn } from "@/lib/utils";
import { FormLabel } from "./FormLabel";
import { FormError } from "./FormError";

export interface FormFieldProps {
  id: string;
  label: string;
  required?: boolean;
  error?: string;
  hint?: string;
  className?: string;
  children: React.ReactNode;
}

export function FormField({
  id,
  label,
  required,
  error,
  hint,
  className,
  children,
}: FormFieldProps) {
  return (
    <div className={cn("flex flex-col gap-1.5", className)}>
      <FormLabel htmlFor={id} required={required}>
        {label}
      </FormLabel>
      {children}
      {hint && !error && (
        <p className="text-xs text-on-surface-variant dark:text-dark-muted">
          {hint}
        </p>
      )}
      <FormError message={error} />
    </div>
  );
}
