# Frontend Blazor — Componentes Reutilizáveis e Tela de Autenticação

> **Regra de ouro do Frontend:** Nunca duplique HTML/CSS de modais, campos ou painéis de marca. Toda tela do Barber ERP deve **reutilizar** os componentes da pasta `Components/Compartilhados/`.

---

## 1. Visão Geral da Reutilização

```mermaid
flowchart TD
    Comp["Components/Compartilhados/"] --> Dlg["DialogoMensagem.razor (Confirmação, Aviso e Erro)"]
    Comp --> Toast["ToastMensagem.razor (Notificação flutuante)"]
    Comp --> Tema["BotaoAlternarTema.razor (Modo Claro e Escuro)"]
    Comp --> Cab["CabecalhoPainel.razor (Barra superior e navegação)"]
    Comp --> Sel["CampoSelecao.razor (Select modo claro/escuro)"]
    Comp --> Marca["PainelMarcaBarbearia.razor (Identidade visual)"]
    Comp --> Campo["CampoFormulario.razor (Input com ícone e senha)"]

    Dlg --> Login["Login.razor (Responsivo + Tema)"]
    Dlg --> Usuarios["Usuarios.razor"]
    Dlg --> Permissoes["Permissoes.razor"]
    Cab --> Painel["Painel.razor"]
    Cab --> Usuarios
    Cab --> Permissoes
    Sel --> Usuarios
    Sel --> Permissoes
    Toast --> Login
    Tema --> Login
    Tema --> Catalogo["CatalogoDialogos.razor"]
    Dlg --> Agenda["Agenda (futuro)"]
    Dlg --> Clientes["Clientes (futuro)"]
    Dlg --> Servicos["Serviços (futuro)"]

    Marca --> Login
    Campo --> Login
    Campo --> Clientes
    Campo --> Servicos
```

---

## 2. Componente Reutilizável: `DialogoMensagem.razor`

Substitui `alert()` / `confirm()` do navegador por diálogos padronizados no **modo escuro de barbearia**:

| Tipo (`TipoDialogo`) | Cor de Destaque | Botões | Exemplo de Uso |
| --- | --- | --- | --- |
| `Confirmacao` | Verde `#3F8F5B` | `Cancelar` + `Confirmar` | *"Confirmar agendamento?"* |
| `Aviso` | Âmbar `#D98E04` | `OK` | *"Horário próximo do limite"* |
| `Erro` | Bordô `#7A1F2B` | `OK` | *"Não foi possível salvar"* |

### Parâmetros
- `Aberto` (`bool`): controla se o modal está visível.
- `Tipo` (`TipoDialogo`): `Confirmacao`, `Aviso` ou `Erro`.
- `Titulo` (`string`): título principal do diálogo.
- `Mensagem` (`string`): texto explicativo.
- `TextoBotaoPrincipal` (`string`): texto do botão de ação (`"Confirmar"` ou `"OK"`).
- `TextoBotaoCancelar` (`string`): texto do botão de cancelar (exibido apenas em `Confirmacao`).
- `AoConfirmar` / `AoCancelar` (`EventCallback`): ações disparadas ao clicar.

### Como reutilizar em qualquer página

```razor
<DialogoMensagem Aberto="@_mostrarConfirmacao"
                 Tipo="TipoDialogo.Confirmacao"
                 Titulo="Confirmar agendamento?"
                 Mensagem="O cliente receberá a confirmação de horário automaticamente após salvar."
                 TextoBotaoPrincipal="Confirmar"
                 TextoBotaoCancelar="Cancelar"
                 AoConfirmar="SalvarAgendamentoAsync"
                 AoCancelar="() => _mostrarConfirmacao = false" />
```

---

## 3. Componente Reutilizável: `CampoFormulario.razor`

Campo de formulário escuro padronizado com rótulo, link opcional à direita (ex.: *"Esqueci minha senha"*) e suporte a `@bind-Valor`.

```razor
<CampoFormulario Id="email"
                 Rotulo="E-mail"
                 Tipo="email"
                 Placeholder="camila@barbeariadompedro.com.br"
                 @bind-Valor="_email" />
```

---

## 4. Componente Reutilizável: `PainelMarcaBarbearia.razor`

Exibe o painel institucional escuro com dourado latão (`#C9A24D`), fonte serifada (`Playfair Display`) e os cards de destaque (*"100% Controle da agenda"* e *"Multi-profissional — Comissões e horários"*).

---

## 5. Rotas Disponíveis

- `/` e `/login`: Tela de Autenticação (`Login.razor`), integrada ao endpoint `POST /api/autenticacao/login` (incluindo seleção de barbearia quando o usuário possui mais de uma).
- `/painel`: Tela inicial (Dashboard) com menu lateral responsivo e cards centrais dos módulos (ver [dashboard-e-modais.md](dashboard-e-modais.md)).
- `/componentes/dialogos`: Catálogo interativo para testar visualmente os diálogos de Confirmação, Aviso e Erro (`CatalogoDialogos.razor`).
