"use client";

import { useState } from "react";
import { Eye, EyeOff, Lock, Phone, ShieldCheck } from "lucide-react";
import { Alert } from "@/components/feedback/Alert";
import type {
  ClientePublico,
  ModoAcessoCliente,
} from "../types/agendamentoPublico";
import {
  formatarCelular,
  validarCelularVerdadeiro,
} from "../utils/formatters";
import { agendamentoPublicoService } from "../services/agendamentoPublicoService";

interface TelaAcessoClienteProps {
  nomeEstabelecimento: string;
  modoAcesso: ModoAcessoCliente;
  simularErro?: boolean;
  onAutenticado: (cliente: ClientePublico) => void;
}

export function TelaAcessoCliente({
  nomeEstabelecimento,
  modoAcesso,
  simularErro = false,
  onAutenticado,
}: TelaAcessoClienteProps) {
  const [celular, setCelular] = useState("");
  const [senha, setSenha] = useState("");
  const [confirmarSenha, setConfirmarSenha] = useState("");
  const [mostrarConfirmacao, setMostrarConfirmacao] = useState(false);
  const [mostrarSenha, setMostrarSenha] = useState(false);

  const [erroCelular, setErroCelular] = useState<string | null>(null);
  const [erroSenha, setErroSenha] = useState<string | null>(null);
  const [erroConfirmacao, setErroConfirmacao] = useState<string | null>(null);
  const [erroGeral, setErroGeral] = useState<string | null>(null);
  const [carregando, setCarregando] = useState(false);

  function aoAlterarCelular(valor: string) {
    setCelular(formatarCelular(valor));
    setErroCelular(null);
    setErroGeral(null);
    if (mostrarConfirmacao) {
      setMostrarConfirmacao(false);
      setConfirmarSenha("");
      setErroConfirmacao(null);
    }
  }

  async function aoEnviar(e: React.FormEvent) {
    e.preventDefault();
    setErroCelular(null);
    setErroSenha(null);
    setErroConfirmacao(null);
    setErroGeral(null);

    if (!validarCelularVerdadeiro(celular)) {
      setErroCelular("Informe um número de celular válido com DDD.");
      return;
    }

    if (senha.trim().length < 4) {
      setErroSenha("A senha deve ter pelo menos 4 caracteres.");
      return;
    }

    if (mostrarConfirmacao) {
      if (!confirmarSenha) {
        setErroConfirmacao("Confirme sua senha para concluir o cadastro.");
        return;
      }
      if (confirmarSenha !== senha) {
        setErroConfirmacao("As senhas não conferem.");
        return;
      }
    }

    setCarregando(true);
    try {
      const resultado = await agendamentoPublicoService.acessarOuCadastrarCliente({
        celular,
        senha,
        confirmarSenha: mostrarConfirmacao ? confirmarSenha : undefined,
        modoAcesso,
        simularErro,
      });

      if (resultado.status === "autenticado") {
        onAutenticado(resultado.cliente);
        return;
      }

      if (resultado.status === "requer_confirmacao_senha") {
        setMostrarConfirmacao(true);
        return;
      }

      setErroGeral(resultado.mensagem);
    } finally {
      setCarregando(false);
    }
  }

  return (
    <div className="flex flex-col gap-6 pb-24">
      <div className="flex flex-col gap-1.5">
        <span className="inline-flex w-fit items-center gap-1.5 rounded-full bg-primary-container px-3 py-1 text-xs font-semibold text-on-primary-container">
          <ShieldCheck className="h-3.5 w-3.5" aria-hidden="true" />
          Acesso rápido
        </span>
        <h2 className="mt-1 text-2xl font-bold tracking-tight text-on-surface dark:text-dark-text">
          {mostrarConfirmacao ? "Confirme sua senha" : "Entre para agendar"}
        </h2>
        <p className="text-sm text-on-surface-variant dark:text-dark-muted">
          {mostrarConfirmacao
            ? "Primeiro acesso com este número! Confirme sua senha para criar seu cadastro."
            : modoAcesso === "auto_cadastro"
              ? `Use seu celular e uma senha para agendar em ${nomeEstabelecimento}. Se for seu primeiro acesso, criamos seu cadastro na hora.`
              : `Informe o celular e a senha cadastrados por ${nomeEstabelecimento}.`}
        </p>
      </div>

      {erroGeral && <Alert variant="error" message={erroGeral} />}

      <form
        id="form-acesso-cliente"
        onSubmit={aoEnviar}
        noValidate
        className="flex flex-col gap-4 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-5 shadow-sm"
      >
        <div className="flex flex-col gap-1.5">
          <label
            htmlFor="acesso-celular"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            Celular com DDD <span className="text-secondary">*</span>
          </label>
          <div className="relative">
            <Phone
              className="pointer-events-none absolute left-3.5 top-1/2 h-[18px] w-[18px] -translate-y-1/2 text-on-surface-variant dark:text-dark-muted"
              aria-hidden="true"
            />
            <input
              id="acesso-celular"
              type="tel"
              inputMode="tel"
              autoComplete="tel"
              placeholder="(11) 99999-9999"
              value={celular}
              onChange={(e) => aoAlterarCelular(e.target.value)}
              aria-invalid={Boolean(erroCelular)}
              className="min-h-[48px] w-full rounded-xl border border-outline dark:border-dark-border bg-surface dark:bg-dark-card pl-10 pr-4 text-base text-on-surface dark:text-dark-text placeholder:text-on-surface-variant/70 focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20"
            />
          </div>
          {erroCelular && (
            <p role="alert" className="text-xs font-medium text-secondary">
              {erroCelular}
            </p>
          )}
        </div>

        <div className="flex flex-col gap-1.5">
          <label
            htmlFor="acesso-senha"
            className="text-sm font-semibold text-on-surface dark:text-dark-text"
          >
            Senha <span className="text-secondary">*</span>
          </label>
          <div className="relative">
            <Lock
              className="pointer-events-none absolute left-3.5 top-1/2 h-[18px] w-[18px] -translate-y-1/2 text-on-surface-variant dark:text-dark-muted"
              aria-hidden="true"
            />
            <input
              id="acesso-senha"
              type={mostrarSenha ? "text" : "password"}
              autoComplete="current-password"
              placeholder="Mínimo 4 caracteres"
              value={senha}
              onChange={(e) => {
                setSenha(e.target.value);
                setErroSenha(null);
                setErroGeral(null);
              }}
              aria-invalid={Boolean(erroSenha)}
              className="min-h-[48px] w-full rounded-xl border border-outline dark:border-dark-border bg-surface dark:bg-dark-card pl-10 pr-12 text-base text-on-surface dark:text-dark-text placeholder:text-on-surface-variant/70 focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20"
            />
            <button
              type="button"
              onClick={() => setMostrarSenha((prev) => !prev)}
              aria-label={mostrarSenha ? "Ocultar senha" : "Mostrar senha"}
              className="absolute right-2 top-1/2 -translate-y-1/2 inline-flex h-9 w-9 items-center justify-center rounded-lg text-on-surface-variant hover:bg-surface-container dark:text-dark-muted dark:hover:bg-dark-card-alt cursor-pointer"
            >
              {mostrarSenha ? (
                <EyeOff className="h-[18px] w-[18px]" aria-hidden="true" />
              ) : (
                <Eye className="h-[18px] w-[18px]" aria-hidden="true" />
              )}
            </button>
          </div>
          {erroSenha && (
            <p role="alert" className="text-xs font-medium text-secondary">
              {erroSenha}
            </p>
          )}
        </div>

        {mostrarConfirmacao && modoAcesso === "auto_cadastro" && (
          <div className="flex flex-col gap-1.5 rounded-xl bg-primary-container/50 dark:bg-dark-card-alt p-3.5">
            <label
              htmlFor="acesso-confirmar-senha"
              className="text-sm font-semibold text-on-surface dark:text-dark-text"
            >
              Confirmar senha <span className="text-secondary">*</span>
            </label>
            <input
              id="acesso-confirmar-senha"
              type={mostrarSenha ? "text" : "password"}
              autoComplete="new-password"
              placeholder="Digite a senha novamente"
              value={confirmarSenha}
              onChange={(e) => {
                setConfirmarSenha(e.target.value);
                setErroConfirmacao(null);
                setErroGeral(null);
              }}
              aria-invalid={Boolean(erroConfirmacao)}
              className="min-h-[48px] w-full rounded-xl border border-outline dark:border-dark-border bg-surface dark:bg-dark-card px-4 text-base text-on-surface dark:text-dark-text placeholder:text-on-surface-variant/70 focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20"
            />
            {erroConfirmacao && (
              <p role="alert" className="text-xs font-medium text-secondary">
                {erroConfirmacao}
              </p>
            )}
          </div>
        )}

        <p className="text-xs text-on-surface-variant dark:text-dark-muted">
          Exemplo pré-cadastrado para teste: <span className="font-mono font-semibold">(11) 98765-4321</span> · senha <span className="font-mono font-semibold">123456</span>
        </p>
      </form>

      <div className="fixed inset-x-0 bottom-0 z-20 border-t border-outline-variant dark:border-dark-border bg-surface/95 dark:bg-dark-card/95 backdrop-blur px-4 py-3">
        <div className="mx-auto max-w-[480px]">
          <button
            type="submit"
            form="form-acesso-cliente"
            disabled={carregando}
            className="min-h-[48px] w-full rounded-xl bg-primary px-5 text-base font-semibold text-on-primary shadow-sm hover:opacity-95 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary focus-visible:ring-offset-2 disabled:opacity-60 transition-opacity cursor-pointer"
          >
            {carregando
              ? "Verificando..."
              : mostrarConfirmacao
                ? "Criar cadastro e continuar"
                : "Continuar"}
          </button>
        </div>
      </div>
    </div>
  );
}
