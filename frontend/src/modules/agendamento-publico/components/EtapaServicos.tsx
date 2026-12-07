"use client";

import { Check, Clock, RefreshCw, WifiOff } from "lucide-react";
import type { ServicoPublico } from "../types/agendamentoPublico";
import { formatarDuracao, formatarMoeda } from "../utils/formatters";
import { BarraProgressoEtapa } from "./BarraProgressoEtapa";

interface EtapaServicosProps {
  servicos: ServicoPublico[];
  carregando: boolean;
  erro: string | null;
  selecionados: ServicoPublico[];
  onAlternarServico: (servico: ServicoPublico) => void;
  onTentarNovamente: () => void;
  onVoltar: () => void;
  onContinuar: () => void;
}

export function EtapaServicos({
  servicos,
  carregando,
  erro,
  selecionados,
  onAlternarServico,
  onTentarNovamente,
  onVoltar,
  onContinuar,
}: EtapaServicosProps) {
  const duracaoTotal = selecionados.reduce((acc, s) => acc + s.duracaoMinutos, 0);
  const valorTotal = selecionados.reduce((acc, s) => acc + s.precoCentavos, 0);

  return (
    <div className="flex flex-col gap-5 pb-32">
      <BarraProgressoEtapa
        etapaAtual={2}
        titulo="Escolha o serviço"
        subtitulo="Você pode selecionar um ou mais serviços"
        onVoltar={onVoltar}
      />

      {carregando && (
        <div className="flex flex-col gap-3" aria-label="Carregando serviços">
          {[1, 2, 3, 4].map((i) => (
            <div
              key={i}
              className="flex flex-col gap-2 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4 animate-pulse"
            >
              <div className="h-4 w-1/2 rounded bg-surface-container dark:bg-dark-card-alt" />
              <div className="h-3 w-3/4 rounded bg-surface-container dark:bg-dark-card-alt" />
              <div className="mt-1 h-4 w-1/3 rounded bg-surface-container dark:bg-dark-card-alt" />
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
          {servicos.map((servico) => {
            const ativo = selecionados.some((s) => s.id === servico.id);
            return (
              <button
                key={servico.id}
                type="button"
                onClick={() => onAlternarServico(servico)}
                aria-pressed={ativo}
                className={`flex items-start justify-between gap-3 rounded-2xl border p-4 text-left shadow-sm transition-all cursor-pointer ${
                  ativo
                    ? "border-2 border-primary bg-primary-container/40 dark:bg-dark-card-alt"
                    : "border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card hover:border-outline"
                }`}
              >
                <div className="min-w-0 flex-1">
                  <p className="text-[15px] font-semibold text-on-surface dark:text-dark-text">
                    {servico.nome}
                  </p>
                  <p className="mt-1 text-xs leading-relaxed text-on-surface-variant dark:text-dark-muted">
                    {servico.descricaoCurta}
                  </p>
                  <div className="mt-2.5 flex items-center gap-3">
                    <span className="inline-flex items-center gap-1 text-xs font-medium text-on-surface-variant dark:text-dark-muted">
                      <Clock className="h-3.5 w-3.5" aria-hidden="true" />
                      {formatarDuracao(servico.duracaoMinutos)}
                    </span>
                    <span className="text-sm font-bold text-primary dark:text-topbar-muted tabular-nums">
                      {formatarMoeda(servico.precoCentavos)}
                    </span>
                  </div>
                </div>

                <span
                  className={`mt-0.5 flex h-6 w-6 shrink-0 items-center justify-center rounded-lg border transition-colors ${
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
        <div className="mx-auto flex max-w-[480px] flex-col gap-2.5">
          {selecionados.length > 0 && (
            <div className="flex items-center justify-between text-xs font-semibold text-on-surface dark:text-dark-text">
              <span>
                {selecionados.length}{" "}
                {selecionados.length === 1 ? "serviço selecionado" : "serviços selecionados"}{" "}
                · {formatarDuracao(duracaoTotal)}
              </span>
              <span className="text-sm font-bold text-primary dark:text-topbar-muted tabular-nums">
                {formatarMoeda(valorTotal)}
              </span>
            </div>
          )}
          <button
            type="button"
            disabled={selecionados.length === 0 || carregando}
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
