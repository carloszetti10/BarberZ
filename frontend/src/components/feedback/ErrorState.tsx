import { AlertTriangle } from "lucide-react";
import { Button } from "@/components/ui/button/Button";
import { cn } from "@/lib/utils";

export function ErrorState({
  message = "Ocorreu um erro ao carregar os dados.",
  onRetry,
  className,
}: {
  message?: string;
  onRetry?: () => void;
  className?: string;
}) {
  return (
    <div
      className={cn(
        "flex flex-col items-center justify-center gap-3 rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-8 text-center",
        className
      )}
    >
      <AlertTriangle className="h-8 w-8 text-secondary" aria-hidden="true" />
      <p className="text-sm text-on-surface dark:text-dark-text">{message}</p>
      {onRetry && (
        <Button variant="outline" size="sm" onClick={onRetry}>
          Tentar novamente
        </Button>
      )}
    </div>
  );
}
