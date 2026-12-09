"use client"; // Indica ao Next.js que este componente roda no navegador

import type { ReactNode } from "react"; // Tipo para os filhos exibidos dentro do layout
import { useRouter } from "next/navigation"; // Hook do Next.js para navegar entre paginas
import { AppShell } from "@/components/layout/AppShell"; // Layout padrao com barra lateral e cabecalho
import { navigationGroups } from "@/components/layout/Navigation"; // Itens do menu lateral
import { useLogoutMutation, useSessaoAtual } from "@/modules/auth"; // Hooks de sessao e logout
import { usuarioSessaoDemo } from "../services/cadastrosStorage"; // Usuario demo para rodar sem backend

// Propriedades aceitas pelo componente wrapper das telas da Etapa 1.
interface CadastroBaseShellProps {
  activeKey: string; // Chave do item ativo no menu lateral
  children: ReactNode; // Conteudo principal da pagina
}

// Mapa simples ligando a chave do menu lateral com a rota correspondente.
const rotasPorChave: Record<string, string> = {
  inicio: "/",
  usuarios: "/usuarios",
  clientes: "/clientes",
  colaboradores: "/profissionais",
  servicos: "/servicos",
  configuracoes: "/configuracoes",
};

export function CadastroBaseShell({ activeKey, children }: CadastroBaseShellProps) {
  // Instancia o roteador para trocar de pagina ao clicar no menu.
  const router = useRouter();
  // Tenta buscar o usuario logado no backend (se estiver rodando).
  const sessaoQuery = useSessaoAtual();
  // Hook para sair da sessao quando o usuario clicar em sair.
  const logoutMutation = useLogoutMutation();

  // Se houver usuario logado real, usa ele; senao usa o usuario demo para poder testar so no front.
  const usuarioAtual = sessaoQuery.data ?? usuarioSessaoDemo;

  // Funcao chamada quando o usuario clica em qualquer item do menu lateral.
  function aoSelecionarMenu(chave: string) {
    // Procura a rota correspondente a chave clicada.
    const destino = rotasPorChave[chave];
    // Se existir rota mapeada, navega para ela.
    if (destino) {
      router.push(destino);
    }
  }

  // Funcao chamada ao clicar no botao de sair no cabecalho.
  function aoSair() {
    // So chama o logout da API se existir uma sessao real conectada.
    if (sessaoQuery.data) {
      logoutMutation.mutate(undefined, {
        onSuccess: () => router.replace("/login"),
      });
    } else {
      // No modo demonstracao (sem backend), volta para o inicio.
      router.push("/");
    }
  }

  return (
    <AppShell
      usuario={usuarioAtual} // Passa os dados do usuario para o cabecalho e menu
      activeKey={activeKey} // Destaca o item atual na barra lateral
      badge={sessaoQuery.data ? undefined : "Modo Front"} // Avisa visualmente quando esta sem backend
      navGroups={navigationGroups} // Lista de links do menu lateral
      onSelectItem={(chave) => aoSelecionarMenu(chave)} // Navegacao ao clicar no menu
      onLogout={aoSair} // Acao do botao sair
    >
      {children}
    </AppShell>
  );
}
