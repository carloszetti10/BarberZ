"use client";

import { Check, RefreshCw, WifiOff } from "lucide-react";
import type { ColaboradorPublico } from "../types/agendamentoPublico";
import { BarraProgressoEtapa } from "./BarraProgressoEtapa";

interface EtapaColaboradoresProps {
  colaboradores: ColaboradorPublico[];
  carregando: boolean;
  erro: string | null;
  selecionado: ColaboradorPublico | null;
  onSelecionar: (colaborador: ColaboradorPublico) => void;
  onTentarNovamente: () => void;
  onVoltar: () => void;
  onContinuar: () => void;
}

export function EtapaColaboradores({
  colaboradores,
  carregando,
  erro,
  selecionado,
  onSelecionar,
  onTentarNovamente,
  onVoltar,
  onContinuar,
}: EtapaColaboradoresProps) {
  return (
    <div className="flex flex-col gap-5 pb-24">
      <BarraProgressoEtapa
        etapaAtual={1}
        titulo="Escolha o profissional"
        subtitulo="Selecione quem vai realizar o seu atendimento"
        onVoltar={onVoltar}
      />

      {carregando && (
        <div className="flex flex-col gap-3" aria-label="Carregando profissionais">
          {[1, 2, 3].map((i) => (
            <div
              key={i}
              className="flex items-center gap-4 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4 animate-pulse"
            >
              <div className="h-14 w-14 shrink-0 rounded-full bg-surface-container dark:bg-dark-card-alt" />
              <div className="flex flex-1 flex-col gap-2">
                <div className="h-4 w-2/3 rounded bg-surface-container dark:bg-dark-card-alt" />
                <div className="h-3 w-1/2 rounded bg-surface-container dark:bg-dark-card-alt" />
              </div>
            </div>
          ))}
        </div>
      )}

      {!carregando && erro && (
        <div className="flex flex-col items-center gap-3 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-6 text-center shadow-sm">
          <div className="flex h-12 w-12 items-center justify-center rounded-full bg-secondary-container text-on-secondary-container">
            <WifiOff className="h-6 w-6" aria-hidden="true" />
          </div>
          <p className="text-sm font-medium text-on-surface dark:text-dark-text">
            {erro}
          </p>
          <button
            type="button"
            onClick={onTentarNovamente}
            className="inline-flex min-h-[44px] items-center gap-2 rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card-alt px-4 text-sm font-semibold text-on-surface dark:text-dark-text hover:bg-surface-container-low cursor-pointer"
          >
            <RefreshCw className="h-4 w-4" aria-hidden="true" />
            <span>Tentar novamente</span>
          </button>
        </div>
      )}

      {!carregando && !erro && (
        <div className="flex flex-col gap-3">
          {colaboradores.map((colaborador) => {
            const ativo = selecionado?.id === colaborador.id;
            return (
              <button
                key={colaborador.id}
                type="button"
                onClick={() => onSelecionar(colaborador)}
                aria-pressed={ativo}
                className={`flex items-center justify-between gap-4 rounded-2xl border p-4 text-left shadow-sm transition-all cursor-pointer ${
                  ativo
                    ? "border-2 border-primary bg-primary-container/40 dark:bg-dark-card-alt"
                    : "border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card hover:border-outline"
                }`}
              >
                <div className="flex items-center gap-3.5 min-w-0">
                  <div className="flex h-14 w-14 shrink-0 items-center justify-center rounded-full bg-primary text-base font-bold text-on-primary">
                    {colaborador.iniciais}
                  </div>
                  <div className="min-w-0">
                    <p className="truncate text-[15px] font-semibold text-on-surface dark:text-dark-text">
                      {colaborador.nome}
                    </p>
                    <p className="mt-0.5 line-clamp-2 text-xs text-on-surface-variant dark:text-dark-muted">
                      {colaborador.especialidade}
                    </p>
                  </div>
                </div>

                <span
                  className={`flex h-6 w-6 shrink-0 items-center justify-center rounded-full border transition-colors ${
                    ativo
                      ? "border-primary bg-primary text-on-primary"
                      : "border-outline dark:border-dark-border bg-transparent"
                  }`}
                >
                  {ativo && <Check className="h-3.5 w-3.5" aria-hidden="true" />}
                </span>
              </button>
            );
          })}
        </div>
      )}

      <div className="fixed inset-x-0 bottom-0 z-20 border-t border-outline-variant dark:border-dark-border bg-surface/95 dark:bg-dark-card/95 backdrop-blur px-4 py-3">
        <div className="mx-auto max-w-[480px]">
          <button
            type="button"
            disabled={!selecionado || carregando}
            onClick={onContinuar}
            className="min-h-[48px] w-full rounded-xl bg-primary px-5 text-base font-semibold text-on-primary shadow-sm hover:opacity-95 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary disabled:pointer-events-none disabled:opacity-50 transition-opacity cursor-pointer"
          >
            Continuar
          </button>
        </div>
      </div>
    </div>
  );
}
