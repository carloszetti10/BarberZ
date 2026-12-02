import { Inbox } from "lucide-react";
import { cn } from "@/lib/utils";

export function EmptyState({
  title = "Nenhum registro encontrado",
  description,
  className,
}: {
  title?: string;
  description?: string;
  className?: string;
}) {
  return (
    <div
      className={cn(
        "flex flex-col items-center justify-center gap-2 rounded-xl border border-dashed border-outline-variant dark:border-dark-border p-8 text-center",
        className
      )}
    >
      <Inbox
        className="h-8 w-8 text-on-surface-variant dark:text-dark-muted"
        aria-hidden="true"
      />
      <p className="text-sm font-semibold text-on-surface dark:text-dark-text">
        {title}
      </p>
      {description && (
        <p className="text-xs text-on-surface-variant dark:text-dark-muted">
          {description}
        </p>
      )}
    </div>
  );
}
