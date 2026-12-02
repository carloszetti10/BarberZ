import * as React from "react";
import { cn } from "@/lib/utils";

export interface FormLabelProps
  extends React.LabelHTMLAttributes<HTMLLabelElement> {
  required?: boolean;
}

export function FormLabel({
  className,
  required,
  children,
  ...props
}: FormLabelProps) {
  return (
    <label
      className={cn(
        "text-[13px] font-semibold text-on-surface dark:text-dark-text",
        className
      )}
      {...props}
    >
      {children}
      {required && <span className="ml-1 text-secondary">*</span>}
    </label>
  );
}
