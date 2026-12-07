"use client";

import { ArrowLeft } from "lucide-react";

interface BarraProgressoEtapaProps {
  etapaAtual: number;
  totalEtapas?: number;
  titulo: string;
  subtitulo?: string;
  onVoltar: () => void;
}

export function BarraProgressoEtapa({
  etapaAtual,
  totalEtapas = 4,
  titulo,
  subtitulo,
  onVoltar,
}: BarraProgressoEtapaProps) {
  const percentual = Math.min(100, Math.max(0, (etapaAtual / totalEtapas) * 100));

  return (
    <div className="flex flex-col gap-3">
      <div className="flex items-center justify-between gap-2">
        <button
          type="button"
          onClick={onVoltar}
          className="inline-flex min-h-[40px] items-center gap-1.5 rounded-xl px-2.5 py-1.5 text-sm font-semibold text-on-surface dark:text-dark-text hover:bg-surface-container dark:hover:bg-dark-card-alt transition-colors cursor-pointer"
        >
          <ArrowLeft className="h-4 w-4" aria-hidden="true" />
          <span>Voltar</span>
        </button>

        <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
          Etapa {etapaAtual} de {totalEtapas}
        </span>
      </div>

      <div
        className="h-1.5 w-full overflow-hidden rounded-full bg-surface-container dark:bg-dark-card-alt"
        role="progressbar"
        aria-valuenow={etapaAtual}
        aria-valuemin={1}
        aria-valuemax={totalEtapas}
      >
        <div
          className="h-full rounded-full bg-primary transition-all duration-300"
          style={{ width: `${percentual}%` }}
        />
      </div>

      <div className="pt-1">
        <h2 className="text-xl font-bold tracking-tight text-on-surface dark:text-dark-text">
          {titulo}
        </h2>
        {subtitulo && (
          <p className="mt-1 text-sm text-on-surface-variant dark:text-dark-muted">
            {subtitulo}
          </p>
        )}
      </div>
    </div>
  );
}
