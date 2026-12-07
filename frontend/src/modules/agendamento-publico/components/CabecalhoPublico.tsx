"use client";

import { CalendarCheck, MapPin, MessageCircle, UserCog } from "lucide-react";
import type { EstabelecimentoPublico } from "../types/agendamentoPublico";

interface CabecalhoPublicoProps {
  estabelecimento: EstabelecimentoPublico;
  mostrarPerfil?: boolean;
  onAbrirPerfil?: () => void;
}

export function CabecalhoPublico({
  estabelecimento,
  mostrarPerfil = false,
  onAbrirPerfil,
}: CabecalhoPublicoProps) {
  const whatsappUrl = `https://wa.me/${estabelecimento.whatsapp}?text=${encodeURIComponent(
    `Olá! Gostaria de falar sobre um agendamento em ${estabelecimento.nome}.`
  )}`;

  return (
    <header className="sticky top-0 z-30 border-b border-outline-variant dark:border-dark-border bg-surface/95 dark:bg-dark-card/95 backdrop-blur">
      <div className="mx-auto flex max-w-5xl items-center justify-between gap-3 px-4 py-3">
        <div className="flex items-center gap-3 min-w-0">
          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-primary text-on-primary shadow-sm">
            <CalendarCheck className="h-5 w-5" aria-hidden="true" />
          </div>
          <div className="min-w-0">
            <h1 className="truncate text-[15px] font-bold leading-tight text-on-surface dark:text-dark-text">
              {estabelecimento.nome}
            </h1>
            <p className="mt-0.5 flex items-center gap-1 truncate text-xs text-on-surface-variant dark:text-dark-muted">
              <MapPin className="h-3.5 w-3.5 shrink-0" aria-hidden="true" />
              <span className="truncate">{estabelecimento.enderecoResumido}</span>
            </p>
          </div>
        </div>

        <div className="flex items-center gap-2 shrink-0">
          {mostrarPerfil && onAbrirPerfil && (
            <button
              type="button"
              onClick={onAbrirPerfil}
              aria-label="Ajustar meu cadastro"
              title="Ajustar meu cadastro"
              className="inline-flex h-10 items-center gap-1.5 rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card-alt px-3 text-xs font-semibold text-on-surface dark:text-dark-text hover:bg-surface-container-low dark:hover:bg-dark-border transition-colors cursor-pointer"
            >
              <UserCog className="h-4 w-4 text-primary dark:text-topbar-muted" aria-hidden="true" />
              <span className="hidden sm:inline">Meu cadastro</span>
            </button>
          )}

          <a
            href={whatsappUrl}
            target="_blank"
            rel="noopener noreferrer"
            aria-label="Falar no WhatsApp"
            title="Falar no WhatsApp"
            className="inline-flex h-10 w-10 items-center justify-center rounded-xl border border-outline-variant dark:border-dark-border bg-confirmed-container text-on-confirmed-container hover:opacity-90 transition-opacity"
          >
            <MessageCircle className="h-5 w-5" aria-hidden="true" />
          </a>
        </div>
      </div>
    </header>
  );
}
