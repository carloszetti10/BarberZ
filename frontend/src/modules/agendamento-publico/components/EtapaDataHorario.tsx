"use client";

import { CalendarX2, RefreshCw, WifiOff } from "lucide-react";
import type { DiaAgenda, PeriodoHorario } from "../types/agendamentoPublico";
import { BarraProgressoEtapa } from "./BarraProgressoEtapa";

interface EtapaDataHorarioProps {
  dias: DiaAgenda[];
  carregando: boolean;
  erro: string | null;
  dataSelecionada: string | null;
  horarioSelecionado: string | null;
  onSelecionarDia: (dataIso: string) => void;
  onSelecionarHorario: (hora: string) => void;
  onTentarNovamente: () => void;
  onVoltar: () => void;
  onContinuar: () => void;
}

const PERIODOS: PeriodoHorario[] = ["Manhã", "Tarde", "Noite"];

export function EtapaDataHorario({
  dias,
  carregando,
  erro,
  dataSelecionada,
  horarioSelecionado,
  onSelecionarDia,
  onSelecionarHorario,
  onTentarNovamente,
  onVoltar,
  onContinuar,
}: EtapaDataHorarioProps) {
  const diaAtual = dias.find((d) => d.dataIso === dataSelecionada) ?? dias[0] ?? null;
  const proximoDiaComVaga = dias.find(
    (d) => d.temVagas && d.dataIso !== diaAtual?.dataIso
  );

  return (
    <div className="flex flex-col gap-5 pb-24">
      <BarraProgressoEtapa
        etapaAtual={3}
        titulo="Escolha dia e horário"
        subtitulo="Horários disponíveis para os próximos 14 dias"
        onVoltar={onVoltar}
      />

      {carregando && (
        <div className="flex flex-col gap-4" aria-label="Carregando horários">
          <div className="flex gap-2 overflow-hidden">
            {[1, 2, 3, 4, 5].map((i) => (
              <div
                key={i}
                className="h-20 w-16 shrink-0 rounded-2xl bg-surface-container dark:bg-dark-card-alt animate-pulse"
              />
            ))}
          </div>
          <div className="grid grid-cols-3 gap-2.5">
            {[1, 2, 3, 4, 5, 6].map((i) => (
              <div
                key={i}
                className="h-12 rounded-xl bg-surface-container dark:bg-dark-card-alt animate-pulse"
              />
            ))}
          </div>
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

      {!carregando && !erro && dias.length > 0 && (
        <>
          <div
            className="flex gap-2 overflow-x-auto pb-2 -mx-1 px-1"
            role="listbox"
            aria-label="Próximos 14 dias"
          >
            {dias.map((dia) => {
              const ativo = dia.dataIso === diaAtual?.dataIso;
              return (
                <button
                  key={dia.dataIso}
                  type="button"
                  role="option"
                  aria-selected={ativo}
                  onClick={() => onSelecionarDia(dia.dataIso)}
                  className={`flex min-w-[66px] shrink-0 flex-col items-center justify-center gap-0.5 rounded-2xl border px-3 py-2.5 transition-all cursor-pointer ${
                    ativo
                      ? "border-primary bg-primary text-on-primary shadow-sm"
                      : dia.ehHoje
                        ? "border-primary/50 bg-primary-container/50 text-on-primary-container dark:bg-dark-card-alt dark:text-dark-text"
                        : "border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card text-on-surface dark:text-dark-text hover:border-outline"
                  }`}
                >
                  <span className="text-[11px] font-medium uppercase opacity-80">
                    {dia.ehHoje ? "Hoje" : dia.diaSemana}
                  </span>
                  <span className="text-lg font-bold leading-tight tabular-nums">
                    {dia.numeroDia}
                  </span>
                  <span className="text-[11px] opacity-80">{dia.mesAbreviado}</span>
                </button>
              );
            })}
          </div>

          {diaAtual && !diaAtual.temVagas ? (
            <div className="flex flex-col items-center gap-3 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-6 text-center shadow-sm">
              <div className="flex h-12 w-12 items-center justify-center rounded-full bg-pending-container text-on-pending-container">
                <CalendarX2 className="h-6 w-6" aria-hidden="true" />
              </div>
              <div>
                <p className="text-sm font-semibold text-on-surface dark:text-dark-text">
                  Sem horários disponíveis neste dia
                </p>
                <p className="mt-1 text-xs text-on-surface-variant dark:text-dark-muted">
                  Todos os horários já foram preenchidos ou o estabelecimento não atende nesta data.
                </p>
              </div>
              {proximoDiaComVaga && (
                <button
                  type="button"
                  onClick={() => onSelecionarDia(proximoDiaComVaga.dataIso)}
                  className="min-h-[44px] rounded-xl bg-primary-container px-4 text-sm font-semibold text-on-primary-container hover:opacity-90 cursor-pointer"
                >
                  Ir para {proximoDiaComVaga.diaSemana}, {proximoDiaComVaga.numeroDia}{" "}
                  {proximoDiaComVaga.mesAbreviado}
                </button>
              )}
            </div>
          ) : (
            diaAtual && (
              <div className="flex flex-col gap-5">
                {PERIODOS.map((periodo) => {
                  const horariosPeriodo = diaAtual.horarios.filter(
                    (h) => h.periodo === periodo
                  );
                  if (horariosPeriodo.length === 0) return null;

                  return (
                    <section key={periodo} className="flex flex-col gap-2.5">
                      <h3 className="text-xs font-semibold uppercase tracking-wide text-on-surface-variant dark:text-dark-muted">
                        {periodo}
                      </h3>
                      <div className="grid grid-cols-3 sm:grid-cols-4 gap-2.5">
                        {horariosPeriodo.map((slot) => {
                          const selecionado =
                            slot.disponivel && horarioSelecionado === slot.hora;
                          return (
                            <button
                              key={slot.hora}
                              type="button"
                              disabled={!slot.disponivel}
                              onClick={() => onSelecionarHorario(slot.hora)}
                              className={`min-h-[44px] rounded-full border px-3 text-sm font-semibold tabular-nums transition-all ${
                                !slot.disponivel
                                  ? "border-outline-variant dark:border-dark-border bg-surface-container dark:bg-dark-card-alt text-on-surface-variant/45 dark:text-dark-muted/40 line-through cursor-not-allowed"
                                  : selecionado
                                    ? "border-primary bg-primary text-on-primary shadow-sm cursor-pointer"
                                    : "border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card text-on-surface dark:text-dark-text hover:border-primary cursor-pointer"
                              }`}
                            >
                              {slot.hora}
                            </button>
                          );
                        })}
                      </div>
                    </section>
                  );
                })}
              </div>
            )
          )}
        </>
      )}

      <div className="fixed inset-x-0 bottom-0 z-20 border-t border-outline-variant dark:border-dark-border bg-surface/95 dark:bg-dark-card/95 backdrop-blur px-4 py-3">
        <div className="mx-auto max-w-[480px]">
          <button
            type="button"
            disabled={!dataSelecionada || !horarioSelecionado || carregando}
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
