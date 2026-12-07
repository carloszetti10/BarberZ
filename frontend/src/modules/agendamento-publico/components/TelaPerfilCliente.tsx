"use client";

import { useState } from "react";
import { ArrowLeft, CheckCircle2 } from "lucide-react";
import { Alert } from "@/components/feedback/Alert";
import type { ClientePublico } from "../types/agendamentoPublico";
import { formatarCelular } from "../utils/formatters";
import { agendamentoPublicoService } from "../services/agendamentoPublicoService";

interface TelaPerfilClienteProps {
  cliente: ClientePublico;
  onAtualizado: (cliente: ClientePublico) => void;
  onVoltar: () => void;
}

export function TelaPerfilCliente({
  cliente,
  onAtualizado,
  onVoltar,
}: TelaPerfilClienteProps) {
  const [nome, setNome] = useState(cliente.nome);
  const [email, setEmail] = useState(cliente.email ?? "");
  const [erroNome, setErroNome] = useState<string | null>(null);
  const [erroEmail, setErroEmail] = useState<string | null>(null);
  const [salvo, setSalvo] = useState(false);
  const [salvando, setSalvando] = useState(false);

  async function aoSalvar(e: React.FormEvent) {
    e.preventDefault();
    setErroNome(null);
    setErroEmail(null);
    setSalvo(false);

    if (nome.trim().length < 2) {
      setErroNome("Informe seu nome completo.");
      return;
    }

    if (email.trim() && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim())) {
      setErroEmail("Informe um e-mail válido.");
      return;
    }

    setSalvando(true);
    try {
      const atualizado = await agendamentoPublicoService.atualizarCadastroCliente({
        id: cliente.id,
        nome,
        email,
      });
      onAtualizado(atualizado);
      setSalvo(true);
    } finally {
      setSalvando(false);
    }
  }

  return (
    <div className="flex flex-col gap-5 pb-24">
      <div className="flex items-center justify-between">
        <button
          type="button"
          onClick={onVoltar}
          className="inline-flex min-h-[40px] items-center gap-1.5 rounded-xl px-2.5 py-1.5 text-sm font-semibold text-on-surface dark:text-dark-text hover:bg-surface-container dark:hover:bg-dark-card-alt transition-colors cursor-pointer"
        >
          <ArrowLeft className="h-4 w-4" aria-hidden="true" />
          <span>Voltar ao agendamento</span>
        </button>
      </div>

      <div>
        <h2 className="text-xl font-bold text-on-surface dark:text-dark-text">
          Ajustar meu cadastro
        </h2>
        <p className="mt-1 text-sm text-on-surface-variant dark:text-dark-muted">
          Complete ou atualize seus dados para agilizar seus próximos agendamentos.
        </p>
      </div>

      {salvo && (
        <Alert
          variant="success"
          message="Seus dados foram atualizados com sucesso."
        />
      )}

      <form
        id="form-perfil-cliente"
        onSubmit={aoSalvar}
        noValidate
        className="flex flex-col gap-4 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-5 shadow-sm"
      >
        <div className="flex flex-col gap-1.5">
          <label
            htmlFor="perfil-celular"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            Celular cadastrado
          </label>
          <input
            id="perfil-celular"
            type="text"
            value={formatarCelular(cliente.celular)}
            disabled
            className="min-h-[48px] w-full rounded-xl border border-outline-variant dark:border-dark-border bg-surface-container-low dark:bg-dark-card-alt px-4 text-base text-on-surface-variant dark:text-dark-muted"
          />
        </div>

        <div className="flex flex-col gap-1.5">
          <label
            htmlFor="perfil-nome"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            Nome completo <span className="text-secondary">*</span>
          </label>
          <input
            id="perfil-nome"
            type="text"
            placeholder="Ex.: Maria Oliveira"
            value={nome}
            onChange={(e) => {
              setNome(e.target.value);
              setErroNome(null);
            }}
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
            htmlFor="perfil-email"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            E-mail (opcional)
          </label>
          <input
            id="perfil-email"
            type="email"
            placeholder="seu@email.com"
            value={email}
            onChange={(e) => {
              setEmail(e.target.value);
              setErroEmail(null);
            }}
            className="min-h-[48px] w-full rounded-xl border border-outline dark:border-dark-border bg-surface dark:bg-dark-card px-4 text-base text-on-surface dark:text-dark-text focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20"
          />
          {erroEmail && (
            <p role="alert" className="text-xs font-medium text-secondary">
              {erroEmail}
            </p>
          )}
        </div>
      </form>

      <div className="fixed inset-x-0 bottom-0 z-20 border-t border-outline-variant dark:border-dark-border bg-surface/95 dark:bg-dark-card/95 backdrop-blur px-4 py-3">
        <div className="mx-auto max-w-[480px]">
          <button
            type="submit"
            form="form-perfil-cliente"
            disabled={salvando}
            className="inline-flex min-h-[48px] w-full items-center justify-center gap-2 rounded-xl bg-primary px-5 text-base font-semibold text-on-primary shadow-sm hover:opacity-95 disabled:opacity-60 transition-opacity cursor-pointer"
          >
            <CheckCircle2 className="h-5 w-5" aria-hidden="true" />
            <span>{salvando ? "Salvando..." : "Salvar cadastro"}</span>
          </button>
        </div>
      </div>
    </div>
  );
}
