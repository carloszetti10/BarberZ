import {
  Home,
  CalendarDays,
  PlusCircle,
  CalendarRange,
  Users,
  IdCard,
  Wallet,
  BarChart3,
  Settings,
  LayoutDashboard,
  Store,
  Award,
  ShieldCheck,
  History,
  Briefcase,
  type LucideIcon,
} from "lucide-react";

export interface NavItem {
  key: string;
  label: string;
  href: string;
  icon: LucideIcon;
  emphasize?: boolean;
  permissao?: string;
}

export const navigationGroups: NavItem[][] = [
  [
    { key: "inicio", label: "Início", href: "/", icon: Home, emphasize: true },
    {
      key: "agenda",
      label: "Agenda",
      href: "#agenda",
      icon: CalendarDays,
      emphasize: true,
    },
  ],
  [
    {
      key: "novo-agendamento",
      label: "Novo agendamento",
      href: "#novo-agendamento",
      icon: PlusCircle,
    },
    {
      key: "horarios-semana",
      label: "Horários da semana",
      href: "#horarios-semana",
      icon: CalendarRange,
    },
    { key: "clientes", label: "Clientes", href: "/clientes", icon: Users },
    {
      key: "colaboradores",
      label: "Profissionais",
      href: "/profissionais",
      icon: IdCard,
    },
    {
      key: "usuarios",
      label: "Usuários e permissões",
      href: "/usuarios",
      icon: ShieldCheck,
      permissao: "usuarios.visualizar",
    },
    {
      key: "servicos",
      label: "Serviços e pacotes",
      href: "/servicos",
      icon: Briefcase,
    },
  ],
  [
    {
      key: "financeiro",
      label: "Financeiro e Caixa",
      href: "#financeiro",
      icon: Wallet,
    },
    {
      key: "relatorios",
      label: "Relatórios",
      href: "#relatorios",
      icon: BarChart3,
    },
    {
      key: "configuracoes",
      label: "Configurações",
      href: "/configuracoes",
      icon: Settings,
    },
  ],
];

export const masterNavigationGroups: NavItem[][] = [
  [
    {
      key: "visao-geral",
      label: "Visão geral",
      href: "#visao-geral",
      icon: LayoutDashboard,
      emphasize: true,
    },
    {
      key: "empresas",
      label: "Empresas",
      href: "#empresas",
      icon: Store,
      emphasize: true,
    },
    {
      key: "usuarios",
      label: "Usuários",
      href: "#usuarios",
      icon: Users,
    },
  ],
  [
    {
      key: "planos",
      label: "Planos e assinaturas",
      href: "#planos",
      icon: Award,
    },
    {
      key: "usuarios-master",
      label: "Usuários master",
      href: "#usuarios-master",
      icon: ShieldCheck,
    },
    {
      key: "logs",
      label: "Logs de acesso",
      href: "#logs",
      icon: History,
    },
  ],
  [
    {
      key: "configuracoes",
      label: "Configurações",
      href: "/configuracoes",
      icon: Settings,
    },
  ],
];
