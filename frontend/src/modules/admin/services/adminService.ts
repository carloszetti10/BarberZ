import { defaultPrimaryColor } from "@/lib/theme";
import type {
  EmpresaMaster,
  PainelGerencialDados,
  UsuarioMasterItem,
} from "../types/admin";
import type {
  EmpresaMasterFormValues,
  UsuarioMasterFormValues,
} from "../schemas/adminSchema";

let estadoPainel: PainelGerencialDados = {
  receitaMensal: "R$ 1.240,00",
  acessosHoje: 12,
  empresas: [
    {
      id: "1",
      nome: "Barbearia Dom Pedro",
      cnpj: "12.345.678/0001-90",
      cidade: "São Paulo, SP",
      responsavel: "Camila Duarte",
      email: "camila@barbeariadompedro.com.br",
      plano: "Plano Pro",
      status: "Ativa",
      corPrimaria: defaultPrimaryColor,
    },
    {
      id: "2",
      nome: "Navalha de Ouro",
      cnpj: "23.456.789/0001-12",
      cidade: "Campinas, SP",
      responsavel: "Marcos Vinícius",
      email: "contato@navalhadeouro.com.br",
      plano: "Plano Essencial",
      status: "Ativa",
      corPrimaria: "#7A1F2B",
    },
    {
      id: "3",
      nome: "Corte & Estilo Studio",
      cnpj: "34.567.890/0001-34",
      cidade: "Curitiba, PR",
      responsavel: "Felipe Andrade",
      email: "felipe@corteestilo.com.br",
      plano: "Plano Pro",
      status: "Ativa",
      corPrimaria: "#1E40AF",
    },
    {
      id: "4",
      nome: "Barbearia Tradicional Sul",
      cnpj: "45.678.901/0001-56",
      cidade: "Porto Alegre, RS",
      responsavel: "Gustavo Lima",
      email: "gestao@tradicionalsul.com.br",
      plano: "Multi-unidade",
      status: "Ativa",
      corPrimaria: "#1F4D3A",
    },
    {
      id: "5",
      nome: "Imperium Barber Club",
      cnpj: "56.789.012/0001-78",
      cidade: "Belo Horizonte, MG",
      responsavel: "André Moreira",
      email: "andre@imperiumbarber.com.br",
      plano: "Plano Essencial",
      status: "Suspensa",
      corPrimaria: defaultPrimaryColor,
    },
  ],
  usuarios: [
    {
      id: "1",
      nome: "Camila Duarte",
      email: "camila@barbeariadompedro.com.br",
      empresa: "Barbearia Dom Pedro",
      perfil: "Administrador da empresa",
      status: "Ativo",
    },
    {
      id: "2",
      nome: "Marcos Vinícius",
      email: "contato@navalhadeouro.com.br",
      empresa: "Navalha de Ouro",
      perfil: "Administrador da empresa",
      status: "Ativo",
    },
    {
      id: "3",
      nome: "Felipe Andrade",
      email: "felipe@corteestilo.com.br",
      empresa: "Corte & Estilo Studio",
      perfil: "Gerente",
      status: "Ativo",
    },
    {
      id: "4",
      nome: "Gustavo Lima",
      email: "gestao@tradicionalsul.com.br",
      empresa: "Barbearia Tradicional Sul",
      perfil: "Administrador da empresa",
      status: "Ativo",
    },
  ],
};

export const adminService = {
  async obterPainel(): Promise<PainelGerencialDados> {
    return {
      ...estadoPainel,
      empresas: [...estadoPainel.empresas],
      usuarios: [...estadoPainel.usuarios],
    };
  },

  async salvarEmpresa(valores: EmpresaMasterFormValues): Promise<EmpresaMaster> {
    if (valores.id) {
      let atualizada: EmpresaMaster | undefined;
      estadoPainel = {
        ...estadoPainel,
        empresas: estadoPainel.empresas.map((item) => {
          if (item.id !== valores.id) return item;
          atualizada = {
            ...item,
            nome: valores.nome,
            cnpj: valores.cnpj,
            cidade: valores.cidade,
            responsavel: valores.responsavel,
            plano: valores.plano,
            status: valores.status,
            corPrimaria: valores.corPrimaria.toUpperCase(),
          };
          return atualizada;
        }),
      };
      if (!atualizada) throw new Error("Empresa não encontrada.");
      return atualizada;
    }

    const nova: EmpresaMaster = {
      id: String(Date.now()),
      nome: valores.nome,
      cnpj: valores.cnpj,
      cidade: valores.cidade,
      responsavel: valores.responsavel,
      email: "",
      plano: valores.plano,
      status: valores.status,
      corPrimaria: valores.corPrimaria.toUpperCase(),
    };
    estadoPainel = {
      ...estadoPainel,
      empresas: [nova, ...estadoPainel.empresas],
    };
    return nova;
  },

  async excluirEmpresa(id: string): Promise<void> {
    estadoPainel = {
      ...estadoPainel,
      empresas: estadoPainel.empresas.filter((e) => e.id !== id),
    };
  },

  async criarUsuario(valores: UsuarioMasterFormValues): Promise<UsuarioMasterItem> {
    const novo: UsuarioMasterItem = {
      id: String(Date.now()),
      nome: valores.nome,
      email: valores.email,
      empresa: valores.empresa,
      perfil: valores.perfil,
      status: valores.status,
    };
    estadoPainel = {
      ...estadoPainel,
      usuarios: [novo, ...estadoPainel.usuarios],
    };
    return novo;
  },
};
