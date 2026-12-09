// Servico simples de armazenamento local (localStorage) para testar a Etapa 1 no frontend.
// Quando o backend estiver pronto, basta trocar estas funcoes pelas chamadas HTTP da API.

import type {
  Cliente,
  ConfiguracaoEmpresa,
  Profissional,
  Servico,
} from "../types/cadastrosBase";
import type { UsuarioSessao } from "@/types/common";

// Chaves usadas no localStorage para guardar cada lista separadamente.
const CHAVE_CLIENTES = "barberz_demo_clientes_v1";
const CHAVE_PROFISSIONAIS = "barberz_demo_profissionais_v1";
const CHAVE_SERVICOS = "barberz_demo_servicos_v1";
const CHAVE_EMPRESA = "barberz_demo_empresa_v1";

// Lista inicial de clientes de exemplo (usada na primeira vez que a tela abre).
const clientesIniciais: Cliente[] = [
  {
    id: 1,
    nome: "Carlos Eduardo Silva",
    telefone: "5563999911111",
    email: "carlos@email.com",
    dataNascimento: "1994-05-12",
    observacao: "Prefere corte social na tesoura.",
    ativo: true,
  },
  {
    id: 2,
    nome: "Mariana Costa",
    telefone: "5563999922222",
    email: "mariana@email.com",
    dataNascimento: "1998-09-20",
    observacao: "",
    ativo: true,
  },
  {
    id: 3,
    nome: "Lucas Ferreira",
    telefone: "5563999933333",
    email: "",
    dataNascimento: "",
    observacao: "Cliente antigo inativado para teste.",
    ativo: false,
  },
];

// Lista inicial de profissionais de exemplo.
const profissionaisIniciais: Profissional[] = [
  {
    id: 1,
    nome: "João Pedro",
    telefone: "5563988811111",
    fotoUrl: "",
    aceitaAgendamentoOnline: true,
    ativo: true,
  },
  {
    id: 2,
    nome: "Rafael Mendes",
    telefone: "5563988822222",
    fotoUrl: "",
    aceitaAgendamentoOnline: true,
    ativo: true,
  },
];

// Lista inicial de servicos de exemplo.
const servicosIniciais: Servico[] = [
  {
    id: 1,
    nome: "Corte masculino",
    descricao: "Corte tradicional ou degradê com acabamento.",
    duracaoMinutos: 30,
    valor: 45,
    permiteAgendamentoOnline: true,
    ativo: true,
  },
  {
    id: 2,
    nome: "Barba completa",
    descricao: "Modelagem com toalha quente e navalha.",
    duracaoMinutos: 20,
    valor: 35,
    permiteAgendamentoOnline: true,
    ativo: true,
  },
  {
    id: 3,
    nome: "Corte + Barba",
    descricao: "Pacote completo de cabelo e barba.",
    duracaoMinutos: 50,
    valor: 75,
    permiteAgendamentoOnline: true,
    ativo: true,
  },
];

// Configuracao inicial da empresa de exemplo.
const empresaInicial: ConfiguracaoEmpresa = {
  nome: "Estabelecimento Modelo",
  slug: "estabelecimento-modelo",
  documento: "",
  telefone: "63999990000",
  email: "contato@empresa.com",
  cep: "77000000",
  logradouro: "Avenida Central",
  numero: "100",
  complemento: "Sala 2",
  bairro: "Centro",
  cidade: "Palmas",
  uf: "TO",
  fusoHorario: "America/Araguaina",
  intervaloAgendamentoMinutos: 30,
  diasAntecedenciaAgendamento: 30,
  minutosAntecedenciaMinima: 60,
  ativa: true,
};

// Usuario padrao exibido no menu lateral caso o usuario abra a tela sem backend rodando.
export const usuarioSessaoDemo: UsuarioSessao = {
  usuarioId: 1,
  nomeUsuario: "Proprietário (Demo)",
  email: "demo@empresa.com",
  ehAdmSistema: false,
  empresaId: 1,
  nomeEmpresa: "Estabelecimento Modelo",
  papel: "Proprietario",
  permissoes: [],
  exigeTrocaSenha: false,
};

// Funcao generica simples para ler dados do localStorage com seguranca.
function lerStorage<T>(chave: string, valorPadrao: T): T {
  // No servidor (SSR), o objeto window nao existe; entao devolve o valor padrao.
  if (typeof window === "undefined") return valorPadrao;
  try {
    // Busca o texto salvo no navegador.
    const texto = window.localStorage.getItem(chave);
    // Se nao houver nada salvo ainda, retorna a lista/objeto inicial.
    if (!texto) return valorPadrao;
    // Converte o texto JSON de volta para objeto JavaScript.
    return JSON.parse(texto) as T;
  } catch {
    // Se der erro ao ler, devolve o padrao para a tela nao quebrar.
    return valorPadrao;
  }
}

// Funcao generica simples para salvar dados no localStorage.
function salvarStorage<T>(chave: string, dados: T): void {
  // Garante que estamos no navegador antes de gravar.
  if (typeof window === "undefined") return;
  // Converte para texto JSON e salva.
  window.localStorage.setItem(chave, JSON.stringify(dados));
}

// --- Funcoes publicas usadas pelas telas ---

export function listarClientesDemo(): Cliente[] {
  return lerStorage(CHAVE_CLIENTES, clientesIniciais);
}

export function salvarClientesDemo(lista: Cliente[]): void {
  salvarStorage(CHAVE_CLIENTES, lista);
}

export function listarProfissionaisDemo(): Profissional[] {
  return lerStorage(CHAVE_PROFISSIONAIS, profissionaisIniciais);
}

export function salvarProfissionaisDemo(lista: Profissional[]): void {
  salvarStorage(CHAVE_PROFISSIONAIS, lista);
}

export function listarServicosDemo(): Servico[] {
  return lerStorage(CHAVE_SERVICOS, servicosIniciais);
}

export function salvarServicosDemo(lista: Servico[]): void {
  salvarStorage(CHAVE_SERVICOS, lista);
}

export function buscarEmpresaDemo(): ConfiguracaoEmpresa {
  return lerStorage(CHAVE_EMPRESA, empresaInicial);
}

export function salvarEmpresaDemo(empresa: ConfiguracaoEmpresa): void {
  salvarStorage(CHAVE_EMPRESA, empresa);
}

// Funcao simples para deixar apenas numeros em campos como telefone, CEP e CPF/CNPJ.
export function somenteNumeros(valor: string): string {
  return valor.replace(/\D/g, "");
}

// Funcao simples para formatar um numero em Real (R$ 0,00).
export function formatarMoeda(valor: number): string {
  return valor.toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL",
  });
}
