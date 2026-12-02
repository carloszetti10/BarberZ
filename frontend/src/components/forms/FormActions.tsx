import * as React from "react";
import { cn } from "@/lib/utils";

export function FormActions({
  className,
  children,
}: {
  className?: string;
  children: React.ReactNode;
}) {
  return (
    <div
      className={cn(
        "flex flex-col-reverse sm:flex-row sm:justify-end gap-2 pt-2",
        className
      )}
    >
      {children}
    </div>
  );
}
