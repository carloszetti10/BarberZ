import type { DiaAgenda, HorarioDisponivel, PeriodoHorario } from "../types/agendamentoPublico";

export function limparCelular(valor: string): string {
  return valor.replace(/\D/g, "").slice(0, 11);
}

export function formatarCelular(valor: string): string {
  const digitos = limparCelular(valor);
  if (digitos.length === 0) return "";
  if (digitos.length <= 2) return `(${digitos}`;
  if (digitos.length <= 6) return `(${digitos.slice(0, 2)}) ${digitos.slice(2)}`;
  if (digitos.length <= 10) {
    return `(${digitos.slice(0, 2)}) ${digitos.slice(2, 6)}-${digitos.slice(6)}`;
  }
  return `(${digitos.slice(0, 2)}) ${digitos.slice(2, 7)}-${digitos.slice(7)}`;
}

/**
 * Valida se o número de celular brasileiro é plausível/verdadeiro:
 * - 11 dígitos (DDD + 9 + 8 dígitos) ou 10 dígitos (DDD + 8 dígitos)
 * - DDD entre 11 e 99
 * - Não pode ser sequência repetida (ex.: 11999999999)
 */
export function validarCelularVerdadeiro(valor: string): boolean {
  const digitos = limparCelular(valor);
  if (digitos.length !== 10 && digitos.length !== 11) return false;
  if (/^(\d)\1+$/.test(digitos)) return false;

  const ddd = Number(digitos.slice(0, 2));
  if (ddd < 11 || ddd > 99) return false;

  if (digitos.length === 11 && digitos[2] !== "9") return false;
  const corpo = digitos.slice(2);
  if (/^(\d)\1+$/.test(corpo)) return false;

  return true;
}

export function formatarMoeda(centavos: number): string {
  return (centavos / 100).toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL",
  });
}

export function formatarDuracao(minutos: number): string {
  if (minutos < 60) return `${minutos} min`;
  const horas = Math.floor(minutos / 60);
  const resto = minutos % 60;
  return resto === 0 ? `${horas}h` : `${horas}h ${resto}min`;
}

export function formatarDataCompleta(dataIso: string): string {
  const [ano, mes, dia] = dataIso.split("-").map(Number);
  const data = new Date(ano, mes - 1, dia);
  return data.toLocaleDateString("pt-BR", {
    weekday: "long",
    day: "2-digit",
    month: "long",
  });
}

const DIAS_SEMANA = ["Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb"];
const MESES = ["Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez"];

function classificarPeriodo(hora: string): PeriodoHorario {
  const h = Number(hora.split(":")[0]);
  if (h < 12) return "Manhã";
  if (h < 18) return "Tarde";
  return "Noite";
}

const GRADE_BASE = [
  "09:00",
  "09:30",
  "10:00",
  "10:30",
  "11:00",
  "11:30",
  "13:30",
  "14:00",
  "14:30",
  "15:00",
  "15:30",
  "16:00",
  "16:30",
  "17:00",
  "18:30",
  "19:00",
  "19:30",
  "20:00",
];

/**
 * Gera os próximos 14 dias com disponibilidade simulada por colaborador.
 * Quando o módulo de disponibilidade do estabelecimento existir no backend,
 * esta função será substituída pela resposta da API.
 */
export function gerarProximos14Dias(colaboradorId: number): DiaAgenda[] {
  const hoje = new Date();
  const dias: DiaAgenda[] = [];

  for (let i = 0; i < 14; i++) {
    const data = new Date(hoje.getFullYear(), hoje.getMonth(), hoje.getDate() + i);
    const ano = data.getFullYear();
    const mes = String(data.getMonth() + 1).padStart(2, "0");
    const diaNum = String(data.getDate()).padStart(2, "0");
    const dataIso = `${ano}-${mes}-${diaNum}`;

    // Simula 1 dia sem vagas (ex.: domingo ou índice 2) para testar estado vazio
    const diaSemVaga = data.getDay() === 0 || i === 2;

    const horarios: HorarioDisponivel[] = diaSemVaga
      ? []
      : GRADE_BASE.map((hora, idx) => ({
          hora,
          periodo: classificarPeriodo(hora),
          disponivel: (idx + i + colaboradorId) % 4 !== 0,
        }));

    dias.push({
      dataIso,
      diaSemana: DIAS_SEMANA[data.getDay()],
      numeroDia: diaNum,
      mesAbreviado: MESES[data.getMonth()],
      ehHoje: i === 0,
      temVagas: horarios.some((h) => h.disponivel),
      horarios,
    });
  }

  return dias;
}
