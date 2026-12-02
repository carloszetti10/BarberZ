# Dashboard Inicial, Menu Lateral e Modais Centrais (`BarberERP.Web`)

Este documento descreve a estrutura da tela inicial (`/painel`), o menu lateral responsivo e o padrão de **cards centrais** adotado para cadastros e gerenciamento rápido sem troca de página.

---

## 1. Arquitetura Visual e Fluxo de Navegação

```mermaid
flowchart TD
    Painel["Painel.razor (/painel)"] --> Menu["MenuLateralPainel.razor (Sidebar + Submenu)"]
    Menu -->|"Dashboard"| Painel
    Menu -->|"Clientes"| MCli["ModalClientes.razor"]
    Menu -->|"Profissionais"| MProf["ModalProfissionais.razor"]
    Menu -->|"Serviços"| MSrv["ModalServicos.razor"]
    Menu -->|"Configurações -> Usuários"| MUsr["ModalUsuarios.razor"]
    Menu -->|"Configurações -> Empresa"| MEmp["ModalEmpresas.razor"]

    MCli --> Base["ModalCentral.razor"]
    MProf --> Base
    MSrv --> Base
    MUsr --> Base
    MEmp --> Base
```

---

## 2. Componentes Criados

| Componente | Local | Responsabilidade |
| --- | --- | --- |
| `ModalCentral.razor` | `Components/Compartilhados/` | Card central responsivo com rolagem interna (`max-h-[90vh]`), cabeçalho fixo e fechamento ao clicar fora ou no botão `X`. |
| `MenuLateralPainel.razor` | `Components/Compartilhados/` | Menu lateral fixo no desktop (`lg:sticky`) e gaveta deslizante no celular, com submenu expansível em **Configurações** (`Usuários` e `Empresa`). |
| `ModalClientes.razor` | `Components/Modulos/Clientes/` | Cadastro rápido e busca/listagem de clientes no card central. |
| `ModalProfissionais.razor` | `Components/Modulos/Profissionais/` | Cadastro de barbeiros e alternância rápida de disponibilidade. |
| `ModalServicos.razor` | `Components/Modulos/Servicos/` | Cadastro de serviços/combos (duração e preço) e listagem do catálogo. |
| `ModalUsuarios.razor` | `Components/Modulos/Usuarios/` | Cadastro de usuários e gerenciamento de status ativo/inativo. |
| `ModalEmpresas.razor` | `Components/Modulos/Empresas/` | Edição dos dados da barbearia; a aba **Cadastrar Empresa** é exibida **somente** quando `EhMaster == true` (`Papel == "AdmSistema"`). |

---

## 3. Decisões de UX e Responsividade (Mobile-First)

- **Alvos de toque confortáveis:** botões interativos de menu, modais e formulários utilizam altura mínima de `44px` (`min-h-[44px]`) para facilitar o uso em celulares.
- **Sem perda de contexto:** cadastros e listagens operacionais abrem em cards centrais (`ModalCentral`) sobre o Dashboard, evitando recarregamentos ou navegação excessiva em telas pequenas.
- **Tema claro/escuro:** todas as superfícies, bordas e textos utilizam os tokens semânticos (`bg-surface`, `dark:bg-dark-card`, `border-outline-variant`, `dark:border-dark-border`), alternáveis via `BotaoAlternarTema`.
