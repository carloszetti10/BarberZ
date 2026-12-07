"use client";

import { useState } from "react";
import { AlertTriangle, Calendar, Clock, RefreshCw, User } from "lucide-react";
import type {
  ColaboradorPublico,
  DiaAgenda,
  EstabelecimentoPublico,
  ServicoPublico,
} from "../types/agendamentoPublico";
import {
  formatarCelular,
  formatarDataCompleta,
  formatarDuracao,
  formatarMoeda,
  validarCelularVerdadeiro,
} from "../utils/formatters";
import { BarraProgressoEtapa } from "./BarraProgressoEtapa";

interface EtapaConfirmacaoProps {
  estabelecimento: EstabelecimentoPublico;
  colaborador: ColaboradorPublico;
  servicos: ServicoPublico[];
  dia: DiaAgenda;
  horario: string;
  nomeInicial: string;
  celularInicial: string;
  confirmando: boolean;
  erroConexao: string | null;
  horarioOcupado: boolean;
  onTrocarHorarioSugerido: (novoHorario: string) => void;
  onVoltar: () => void;
  onConfirmar: (dados: {
    nome: string;
    celular: string;
    observacao?: string;
  }) => void;
}

export function EtapaConfirmacao({
  estabelecimento,
  colaborador,
  servicos,
  dia,
  horario,
  nomeInicial,
  celularInicial,
  confirmando,
  erroConexao,
  horarioOcupado,
  onTrocarHorarioSugerido,
  onVoltar,
  onConfirmar,
}: EtapaConfirmacaoProps) {
  const [nome, setNome] = useState(nomeInicial);
  const [celular, setCelular] = useState(formatarCelular(celularInicial));
  const [observacao, setObservacao] = useState("");
  const [erroNome, setErroNome] = useState<string | null>(null);
  const [erroCelular, setErroCelular] = useState<string | null>(null);

  const duracaoTotal = servicos.reduce((acc, s) => acc + s.duracaoMinutos, 0);
  const valorTotal = servicos.reduce((acc, s) => acc + s.precoCentavos, 0);

  const horariosSugeridos = dia.horarios
    .filter((h) => h.disponivel && h.hora !== horario)
    .slice(0, 4);

  function aoEnviar(e: React.FormEvent) {
    e.preventDefault();
    setErroNome(null);
    setErroCelular(null);

    if (nome.trim().length < 2) {
      setErroNome("Informe seu nome para identificar o agendamento.");
      return;
    }

    if (!validarCelularVerdadeiro(celular)) {
      setErroCelular("Informe um celular válido com DDD.");
      return;
    }

    onConfirmar({
      nome: nome.trim(),
      celular,
      observacao: observacao.trim() || undefined,
    });
  }

  return (
    <div className="flex flex-col gap-5 pb-24">
      <BarraProgressoEtapa
        etapaAtual={4}
        titulo="Seus dados e confirmação"
        subtitulo="Confira os detalhes antes de finalizar"
        onVoltar={onVoltar}
      />

      {horarioOcupado && (
        <div
          role="alert"
          className="flex flex-col gap-3 rounded-2xl border border-pending bg-pending-container p-4 text-on-pending-container"
        >
          <div className="flex items-start gap-2.5">
            <AlertTriangle className="mt-0.5 h-5 w-5 shrink-0" aria-hidden="true" />
            <div className="text-sm">
              <p className="font-semibold">
                Este horário ({horario}) acabou de ser ocupado!
              </p>
              <p className="mt-0.5 text-xs opacity-90">
                Escolha uma das sugestões abaixo ou volte para selecionar outro horário.
              </p>
            </div>
          </div>

          {horariosSugeridos.length > 0 && (
            <div className="flex flex-wrap gap-2">
              {horariosSugeridos.map((sugestao) => (
                <button
                  key={sugestao.hora}
                  type="button"
                  onClick={() => onTrocarHorarioSugerido(sugestao.hora)}
                  className="min-h-[40px] rounded-full border border-on-pending-container/30 bg-surface px-3.5 text-xs font-bold text-on-surface hover:border-primary cursor-pointer"
                >
                  {sugestao.hora}
                </button>
              ))}
            </div>
          )}
        </div>
      )}

      {erroConexao && (
        <div
          role="alert"
          className="flex items-center justify-between gap-3 rounded-2xl border border-secondary bg-secondary-container p-4 text-on-secondary-container"
        >
          <p className="text-xs font-semibold">{erroConexao}</p>
          <button
            type="submit"
            form="form-confirmacao"
            className="inline-flex shrink-0 items-center gap-1 rounded-lg bg-surface px-3 py-1.5 text-xs font-semibold text-on-surface cursor-pointer"
          >
            <RefreshCw className="h-3.5 w-3.5" aria-hidden="true" />
            Tentar novamente
          </button>
        </div>
      )}

      <section
        aria-label="Resumo do agendamento"
        className="flex flex-col gap-3 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4 shadow-sm"
      >
        <div className="flex items-center justify-between border-b border-outline-variant dark:border-dark-border pb-3">
          <div className="flex items-center gap-2.5">
            <div className="flex h-10 w-10 items-center justify-center rounded-full bg-primary text-xs font-bold text-on-primary">
              {colaborador.iniciais}
            </div>
            <div>
              <p className="text-xs text-on-surface-variant dark:text-dark-muted">
                Profissional
              </p>
              <p className="text-sm font-semibold text-on-surface dark:text-dark-text">
                {colaborador.nome}
              </p>
            </div>
          </div>
          <span className="text-base font-bold text-primary dark:text-topbar-muted tabular-nums">
            {formatarMoeda(valorTotal)}
          </span>
        </div>

        <div className="flex flex-col gap-2 text-xs text-on-surface-variant dark:text-dark-muted">
          <div className="flex items-center gap-2 text-on-surface dark:text-dark-text">
            <Calendar className="h-4 w-4 text-primary dark:text-topbar-muted" aria-hidden="true" />
            <span className="capitalize font-medium">
              {formatarDataCompleta(dia.dataIso)} às {horario}
            </span>
          </div>
          <div className="flex items-center gap-2">
            <Clock className="h-4 w-4 text-primary dark:text-topbar-muted" aria-hidden="true" />
            <span>Duração total: {formatarDuracao(duracaoTotal)}</span>
          </div>
          <div className="flex items-start gap-2">
            <User className="mt-0.5 h-4 w-4 shrink-0 text-primary dark:text-topbar-muted" aria-hidden="true" />
            <span>
              {servicos.map((s) => s.nome).join(" + ")}
            </span>
          </div>
        </div>
      </section>

      <form
        id="form-confirmacao"
        onSubmit={aoEnviar}
        noValidate
        className="flex flex-col gap-4 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-5 shadow-sm"
      >
        <div className="flex flex-col gap-1.5">
          <label
            htmlFor="conf-nome"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            Nome <span className="text-secondary">*</span>
          </label>
          <input
            id="conf-nome"
            type="text"
            autoComplete="name"
            placeholder="Como devemos te chamar?"
            value={nome}
            onChange={(e) => {
              setNome(e.target.value);
              setErroNome(null);
            }}
            aria-invalid={Boolean(erroNome)}
            className="min-h-[48px] w-full rounded-xl border border-outline dark:border-dark-border bg-surface dark:bg-dark-card px-4 text-base text-on-surface dark:text-dark-text focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20"
          />
          {erroNome && (
            <p role="alert" className="text-xs font-medium text-secondary">
              {erroNome}
            </p>
          )}
        </div>

        <div className="flex flex-col gap-1.5">
          <label
            htmlFor="conf-celular"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            Celular <span className="text-secondary">*</span>
          </label>
          <input
            id="conf-celular"
            type="tel"
            inputMode="tel"
            autoComplete="tel"
            placeholder="(11) 99999-9999"
            value={celular}
            onChange={(e) => {
              setCelular(formatarCelular(e.target.value));
              setErroCelular(null);
            }}
            aria-invalid={Boolean(erroCelular)}
            className="min-h-[48px] w-full rounded-xl border border-outline dark:border-dark-border bg-surface dark:bg-dark-card px-4 text-base text-on-surface dark:text-dark-text focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20"
          />
          {erroCelular && (
            <p role="alert" className="text-xs font-medium text-secondary">
              {erroCelular}
            </p>
          )}
        </div>

        <div className="flex flex-col gap-1.5">
          <label
            htmlFor="conf-obs"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            Observação (opcional)
          </label>
          <textarea
            id="conf-obs"
            rows={2}
            placeholder="Alguma preferência ou informação importante?"
            value={observacao}
            onChange={(e) => setObservacao(e.target.value)}
            className="w-full rounded-xl border border-outline dark:border-dark-border bg-surface dark:bg-dark-card px-4 py-3 text-base text-on-surface dark:text-dark-text focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20"
          />
        </div>
      </form>

      <p className="px-1 text-center text-xs leading-relaxed text-on-surface-variant dark:text-dark-muted">
        {estabelecimento.politicaCancelamento}
      </p>

      <div className="fixed inset-x-0 bottom-0 z-20 border-t border-outline-variant dark:border-dark-border bg-surface/95 dark:bg-dark-card/95 backdrop-blur px-4 py-3">
        <div className="mx-auto max-w-[480px]">
          <button
            type="submit"
            form="form-confirmacao"
            disabled={confirmando}
            className="min-h-[48px] w-full rounded-xl bg-primary px-5 text-base font-semibold text-on-primary shadow-sm hover:opacity-95 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary disabled:opacity-60 transition-opacity cursor-pointer"
          >
            {confirmando ? "Confirmando..." : "Confirmar agendamento"}
          </button>
        </div>
      </div>
    </div>
  );
}
