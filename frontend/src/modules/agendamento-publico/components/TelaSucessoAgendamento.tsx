"use client";

import {
  CalendarPlus,
  CheckCircle2,
  MapPin,
  MessageCircle,
  RotateCcw,
} from "lucide-react";
import type { AgendamentoConfirmado } from "../types/agendamentoPublico";
import {
  formatarDataCompleta,
  formatarDuracao,
  formatarMoeda,
} from "../utils/formatters";

interface TelaSucessoAgendamentoProps {
  agendamento: AgendamentoConfirmado;
  onReagendarOuCancelar: () => void;
}

function gerarArquivoCalendario(agendamento: AgendamentoConfirmado) {
  const [ano, mes, dia] = agendamento.dataIso.split("-").map(Number);
  const [hora, minuto] = agendamento.horario.split(":").map(Number);

  const inicio = new Date(ano, mes - 1, dia, hora, minuto);
  const fim = new Date(inicio.getTime() + agendamento.duracaoTotalMinutos * 60_000);

  const formatarIcs = (d: Date) =>
    d
      .toISOString()
      .replace(/[-:]/g, "")
      .replace(/\.\d{3}Z$/, "Z");

  const conteudo = [
    "BEGIN:VCALENDAR",
    "VERSION:2.0",
    "PRODID:-//Agenda ERP//Agendamento Online//PT-BR",
    "BEGIN:VEVENT",
    `UID:${agendamento.codigo}@agendaerp`,
    `DTSTAMP:${formatarIcs(new Date())}`,
    `DTSTART:${formatarIcs(inicio)}`,
    `DTEND:${formatarIcs(fim)}`,
    `SUMMARY:Agendamento - ${agendamento.estabelecimento.nome}`,
    `DESCRIPTION:Profissional: ${agendamento.colaborador.nome} | Serviços: ${agendamento.servicos.map((s) => s.nome).join(", ")}`,
    `LOCATION:${agendamento.estabelecimento.enderecoResumido}`,
    "END:VEVENT",
    "END:VCALENDAR",
  ].join("\r\n");

  const blob = new Blob([conteudo], { type: "text/calendar;charset=utf-8" });
  const url = URL.createObjectURL(blob);
  const link = document.createElement("a");
  link.href = url;
  link.download = `agendamento-${agendamento.codigo.toLowerCase()}.ics`;
  link.click();
  URL.revokeObjectURL(url);
}

export function TelaSucessoAgendamento({
  agendamento,
  onReagendarOuCancelar,
}: TelaSucessoAgendamentoProps) {
  const mapaUrl = `https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(
    agendamento.estabelecimento.enderecoResumido
  )}`;

  const whatsappUrl = `https://wa.me/${agendamento.estabelecimento.whatsapp}?text=${encodeURIComponent(
    `Olá! Meu agendamento (${agendamento.codigo}) foi confirmado para ${formatarDataCompleta(
      agendamento.dataIso
    )} às ${agendamento.horario} com ${agendamento.colaborador.nome}.`
  )}`;

  return (
    <div className="flex flex-col items-center gap-6 py-4 text-center">
      <div className="flex flex-col items-center gap-3">
        <div className="flex h-20 w-20 items-center justify-center rounded-full bg-confirmed-container text-confirmed">
          <CheckCircle2 className="h-12 w-12" aria-hidden="true" />
        </div>
        <h2 className="text-2xl font-bold tracking-tight text-on-surface dark:text-dark-text">
          Agendamento confirmado!
        </h2>
        <p className="text-sm text-on-surface-variant dark:text-dark-muted">
          Código do agendamento:{" "}
          <span className="font-mono font-semibold text-on-surface dark:text-dark-text">
            {agendamento.codigo}
          </span>
        </p>
      </div>

      <section
        aria-label="Detalhes do agendamento"
        className="w-full rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-5 text-left shadow-sm"
      >
        <div className="flex flex-col gap-3 text-sm">
          <div className="flex justify-between gap-3 border-b border-outline-variant dark:border-dark-border pb-3">
            <span className="text-on-surface-variant dark:text-dark-muted">
              Profissional
            </span>
            <span className="font-semibold text-on-surface dark:text-dark-text">
              {agendamento.colaborador.nome}
            </span>
          </div>

          <div className="flex justify-between gap-3 border-b border-outline-variant dark:border-dark-border pb-3">
            <span className="text-on-surface-variant dark:text-dark-muted">
              Data e horário
            </span>
            <span className="text-right font-semibold capitalize text-on-surface dark:text-dark-text">
              {formatarDataCompleta(agendamento.dataIso)} · {agendamento.horario}
            </span>
          </div>

          <div className="flex justify-between gap-3 border-b border-outline-variant dark:border-dark-border pb-3">
            <span className="text-on-surface-variant dark:text-dark-muted">
              Serviços
            </span>
            <span className="text-right font-medium text-on-surface dark:text-dark-text">
              {agendamento.servicos.map((s) => s.nome).join(" + ")}
            </span>
          </div>

          <div className="flex justify-between gap-3 border-b border-outline-variant dark:border-dark-border pb-3">
            <span className="text-on-surface-variant dark:text-dark-muted">
              Duração
            </span>
            <span className="font-medium text-on-surface dark:text-dark-text">
              {formatarDuracao(agendamento.duracaoTotalMinutos)}
            </span>
          </div>

          <div className="flex justify-between gap-3">
            <span className="text-on-surface-variant dark:text-dark-muted">
              Valor total
            </span>
            <span className="text-base font-bold text-primary dark:text-topbar-muted tabular-nums">
              {formatarMoeda(agendamento.valorTotalCentavos)}
            </span>
          </div>
        </div>
      </section>

      <div className="flex w-full flex-col gap-3">
        <button
          type="button"
          onClick={() => gerarArquivoCalendario(agendamento)}
          className="inline-flex min-h-[48px] w-full items-center justify-center gap-2 rounded-xl bg-primary px-5 text-base font-semibold text-on-primary shadow-sm hover:opacity-95 cursor-pointer"
        >
          <CalendarPlus className="h-5 w-5" aria-hidden="true" />
          <span>Adicionar ao calendário</span>
        </button>

        <div className="grid grid-cols-2 gap-3">
          <a
            href={mapaUrl}
            target="_blank"
            rel="noopener noreferrer"
            className="inline-flex min-h-[48px] items-center justify-center gap-2 rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card px-3 text-sm font-semibold text-on-surface dark:text-dark-text hover:bg-surface-container-low dark:hover:bg-dark-card-alt"
          >
            <MapPin className="h-4 w-4 text-primary dark:text-topbar-muted" aria-hidden="true" />
            <span>Ver rota no mapa</span>
          </a>

          <a
            href={whatsappUrl}
            target="_blank"
            rel="noopener noreferrer"
            className="inline-flex min-h-[48px] items-center justify-center gap-2 rounded-xl border border-outline-variant dark:border-dark-border bg-confirmed-container px-3 text-sm font-semibold text-on-confirmed-container hover:opacity-90"
          >
            <MessageCircle className="h-4 w-4" aria-hidden="true" />
            <span>Falar no WhatsApp</span>
          </a>
        </div>
      </div>

      <button
        type="button"
        onClick={onReagendarOuCancelar}
        className="inline-flex items-center gap-1.5 text-sm font-semibold text-on-surface-variant dark:text-dark-muted underline-offset-4 hover:underline cursor-pointer"
      >
        <RotateCcw className="h-4 w-4" aria-hidden="true" />
        <span>Cancelar ou reagendar</span>
      </button>
    </div>
  );
}
