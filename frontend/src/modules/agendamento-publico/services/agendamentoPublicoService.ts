import type {
  AgendamentoConfirmado,
  ClientePublico,
  ColaboradorPublico,
  DiaAgenda,
  EstabelecimentoPublico,
  ModoAcessoCliente,
  ResultadoAcessoCliente,
  ServicoPublico,
} from "../types/agendamentoPublico";
import { gerarProximos14Dias, limparCelular } from "../utils/formatters";

const esperar = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

const CLIENTES_MOCK: Array<ClientePublico & { senha: string }> = [
  {
    id: 1,
    nome: "Carlos Silva",
    celular: "11987654321",
    email: "carlos@exemplo.com",
    senha: "123456",
  },
];

const COLABORADORES_MOCK: ColaboradorPublico[] = [
  {
    id: 1,
    nome: "Rafael Mendes",
    especialidade: "Atendimento Geral e Consultoria",
    iniciais: "RM",
  },
  {
    id: 2,
    nome: "Camila Ferreira",
    especialidade: "Procedimentos Completos e Pacotes",
    iniciais: "CF",
  },
  {
    id: 3,
    nome: "Lucas Oliveira",
    especialidade: "Atendimento Express e Personalizado",
    iniciais: "LO",
  },
];

const SERVICOS_MOCK: ServicoPublico[] = [
  {
    id: 1,
    nome: "Atendimento Padrão",
    descricaoCurta: "Sessão individual completa com avaliação inicial.",
    duracaoMinutos: 40,
    precoCentavos: 6500,
  },
  {
    id: 2,
    nome: "Atendimento Express",
    descricaoCurta: "Serviço rápido focado em manutenção e ajuste.",
    duracaoMinutos: 25,
    precoCentavos: 4000,
  },
  {
    id: 3,
    nome: "Pacote Completo",
    descricaoCurta: "Combo com atendimento principal + serviço complementar.",
    duracaoMinutos: 60,
    precoCentavos: 9500,
  },
  {
    id: 4,
    nome: "Consultoria Personalizada",
    descricaoCurta: "Análise detalhada e plano sob medida para sua necessidade.",
    duracaoMinutos: 45,
    precoCentavos: 8000,
  },
];

function formatarNomePorSlug(slug: string): string {
  const limpo = decodeURIComponent(slug).replace(/[-_]+/g, " ").trim();
  if (!limpo) return "Estabelecimento Central";
  return limpo.replace(/\b\w/g, (l) => l.toUpperCase());
}

export const agendamentoPublicoService = {
  async obterEstabelecimento(
    slug: string,
    modoOverride?: ModoAcessoCliente,
    simularErro = false
  ): Promise<EstabelecimentoPublico> {
    await esperar(350);
    if (simularErro) {
      throw new Error("Não foi possível carregar os dados do estabelecimento.");
    }

    return {
      id: 1,
      slug,
      nome: formatarNomePorSlug(slug),
      enderecoResumido: "Av. Paulista, 1200 — Bela Vista, São Paulo",
      whatsapp: "5511999999999",
      corPrimaria: null,
      politicaCancelamento:
        "Cancelamentos ou reagendamentos podem ser feitos sem custo com até 2 horas de antecedência.",
      modoAcessoCliente: modoOverride ?? "auto_cadastro",
    };
  },

  async acessarOuCadastrarCliente(params: {
    celular: string;
    senha: string;
    confirmarSenha?: string;
    modoAcesso: ModoAcessoCliente;
    simularErro?: boolean;
  }): Promise<ResultadoAcessoCliente> {
    await esperar(400);
    if (params.simularErro) {
      return {
        status: "erro",
        mensagem: "Falha de conexão ao validar seu acesso. Tente novamente.",
      };
    }

    const celularLimpo = limparCelular(params.celular);
    const existente = CLIENTES_MOCK.find((c) => c.celular === celularLimpo);

    if (existente) {
      if (existente.senha !== params.senha) {
        return {
          status: "erro",
          mensagem: "Senha incorreta para este número de celular.",
        };
      }
      return {
        status: "autenticado",
        cliente: {
          id: existente.id,
          nome: existente.nome,
          celular: existente.celular,
          email: existente.email,
        },
      };
    }

    if (params.modoAcesso === "somente_cadastrados") {
      return {
        status: "erro",
        mensagem:
          "Número não encontrado. Este estabelecimento realiza o cadastro diretamente pela recepção.",
      };
    }

    if (params.confirmarSenha === undefined) {
      return { status: "requer_confirmacao_senha" };
    }

    if (params.confirmarSenha !== params.senha) {
      return {
        status: "erro",
        mensagem: "As senhas não conferem. Verifique e tente novamente.",
      };
    }

    const novoCliente: ClientePublico & { senha: string } = {
      id: CLIENTES_MOCK.length + 1,
      nome: "",
      celular: celularLimpo,
      senha: params.senha,
    };
    CLIENTES_MOCK.push(novoCliente);

    return {
      status: "autenticado",
      cliente: {
        id: novoCliente.id,
        nome: novoCliente.nome,
        celular: novoCliente.celular,
      },
    };
  },

  async atualizarCadastroCliente(params: {
    id: number;
    nome: string;
    email?: string;
  }): Promise<ClientePublico> {
    await esperar(300);
    const encontrado = CLIENTES_MOCK.find((c) => c.id === params.id);
    if (encontrado) {
      encontrado.nome = params.nome.trim();
      encontrado.email = params.email?.trim() || undefined;
      return {
        id: encontrado.id,
        nome: encontrado.nome,
        celular: encontrado.celular,
        email: encontrado.email,
      };
    }
    return {
      id: params.id,
      nome: params.nome.trim(),
      celular: "",
      email: params.email?.trim() || undefined,
    };
  },

  async listarColaboradores(simularErro = false): Promise<ColaboradorPublico[]> {
    await esperar(450);
    if (simularErro) {
      throw new Error("Não foi possível carregar os colaboradores.");
    }
    return COLABORADORES_MOCK;
  },

  async listarServicos(simularErro = false): Promise<ServicoPublico[]> {
    await esperar(400);
    if (simularErro) {
      throw new Error("Não foi possível carregar os serviços.");
    }
    return SERVICOS_MOCK;
  },

  async listarAgenda14Dias(
    colaboradorId: number,
    simularErro = false
  ): Promise<DiaAgenda[]> {
    await esperar(450);
    if (simularErro) {
      throw new Error("Não foi possível carregar os horários disponíveis.");
    }
    return gerarProximos14Dias(colaboradorId);
  },

  async confirmarAgendamento(params: {
    estabelecimento: EstabelecimentoPublico;
    colaborador: ColaboradorPublico;
    servicos: ServicoPublico[];
    dataIso: string;
    horario: string;
    clienteNome: string;
    clienteCelular: string;
    observacao?: string;
    simularHorarioOcupado?: boolean;
    simularErro?: boolean;
  }): Promise<AgendamentoConfirmado> {
    await esperar(500);
    if (params.simularErro) {
      throw new Error("Erro de conexão ao confirmar o agendamento.");
    }
    if (params.simularHorarioOcupado) {
      throw new Error("HORARIO_OCUPADO");
    }

    const duracaoTotalMinutos = params.servicos.reduce(
      (acc, s) => acc + s.duracaoMinutos,
      0
    );
    const valorTotalCentavos = params.servicos.reduce(
      (acc, s) => acc + s.precoCentavos,
      0
    );

    return {
      codigo: `AG-${Math.floor(100000 + Math.random() * 900000)}`,
      estabelecimento: params.estabelecimento,
      colaborador: params.colaborador,
      servicos: params.servicos,
      dataIso: params.dataIso,
      horario: params.horario,
      duracaoTotalMinutos,
      valorTotalCentavos,
      clienteNome: params.clienteNome.trim(),
      clienteCelular: params.clienteCelular,
      observacao: params.observacao?.trim() || undefined,
    };
  },
};
