# Registro de Alterações

Histórico de alterações solicitadas e aplicadas no projeto.

## 2026-12-07 — Remoção da opção "Manter conectado" na tela de login

- **Solicitação:** Remover a caixa de seleção ("Manter conectado neste dispositivo") do formulário de login.
- **Alterações realizadas:**
  - `frontend/src/app/login/page.tsx`: removida a renderização do `<Checkbox>` de `manterConectado`, o import não utilizado de `Checkbox`, o valor padrão `manterConectado: false` e o envio desse campo nas chamadas de login (`onSubmit` e `selecionarEmpresa`).
  - `frontend/src/modules/auth/schemas/loginSchema.ts`: removido o campo opcional `manterConectado` do schema de validação Zod (`loginSchema`).
- **Observação:** A propriedade opcional `manterConectado?: boolean` foi mantida em `RequisicaoLogin` (`frontend/src/modules/auth/types/auth.ts`) apenas para compatibilidade de tipagem com o contrato da API.

## 2026-12-07 — Modo de preview do painel inicial sem login (apenas desenvolvimento)

- **Solicitação:** Permitir visualizar o painel inicial (`/`) sem precisar autenticar na API durante o desenvolvimento.
- **Alterações realizadas:**
  - `frontend/src/modules/auth/hooks/useAuth.ts`: adicionada verificação `isDevBypassAuth` (`process.env.NODE_ENV === "development" && process.env.NEXT_PUBLIC_DEV_BYPASS_AUTH === "true"`). Quando ativa, `useSessaoAtual` retorna um `UsuarioAutenticado` fictício (`devMockUsuario`) sem chamar `/api/autenticacao/eu`, e `useLogoutMutation` resolve localmente sem erro caso o backend esteja desligado.
  - `frontend/.env.local.example`: adicionada a variável `NEXT_PUBLIC_DEV_BYPASS_AUTH=false` como exemplo.
  - `frontend/.env.local`: criado localmente (ignorado pelo Git) com `NEXT_PUBLIC_DEV_BYPASS_AUTH=true` para uso imediato em `npm run dev`.
- **Segurança:** O bypass só funciona quando `NODE_ENV === "development"` e a flag está explicitamente `true`, não tendo efeito em builds de produção (`next build` / `next start`).

## 2026-12-07 — Generalização de nomenclatura e elementos visuais (Agendamento Geral)

- **Solicitação:** Adaptar elementos visuais e nomenclaturas do frontend de barbearia para um sistema de agendamento geral.
- **Alterações realizadas:**
  - **Marca e metadados:** `Barber ERP` / `Gestão para Barbearias` atualizados para `Agenda ERP` / `Gestão e Agendamentos` em `frontend/src/config/site.ts`, `frontend/src/app/layout.tsx`, `frontend/src/app/globals.css`, `frontend/src/components/layout/Header.tsx` e `frontend/src/app/login/page.tsx`.
  - **Ícones:** Substituído o ícone de tesoura (`Scissors`) por `CalendarCheck` no cabeçalho (`Header.tsx`) e no login (`login/page.tsx`), e por `Briefcase` no item de serviços da navegação (`Navigation.tsx`), dashboard (`dashboard/types/dashboard.ts`, `dashboard/services/dashboardService.ts`) e página inicial (`app/page.tsx`).
  - **Textos e placeholders:**
    - `frontend/src/app/page.tsx`: `"Menu rápido da barbearia"` -> `"Menu rápido do estabelecimento"`.
    - `frontend/src/modules/dashboard/services/dashboardService.ts` e `Navigation.tsx`: `"Serviços e Combos"` -> `"Serviços e Pacotes"` (e `"Serviços e pacotes"` no menu).
    - `frontend/src/app/admin/page.tsx`: substituídas referências a `"barbearias"` por `"empresas"` nos subtítulos e atualizados placeholders (`Empresa Central`, `empresa-central`, `joao@empresa.com`, `usuario@empresa.com.br`).
    - `frontend/src/components/layout/Sidebar.tsx`: atualizado comentário para `"Seletor da conta / empresa"`.
    - `frontend/src/modules/auth/hooks/useAuth.ts`: atualizado usuário de preview para `preview@agendaerp.local` e `Empresa Preview`.
  - **Tipagem:** Renomeada a interface `UsuarioBarbearia` para `UsuarioEmpresa` em `frontend/src/modules/usuarios/types/usuarios.ts`, `usuariosService.ts` e `app/usuarios/page.tsx`.
- **Observação de compatibilidade:** Mantido o cabeçalho HTTP `X-Requested-With: "BarberERP"` em `frontend/src/services/api/httpClient.ts` e as chaves de `localStorage` em `AppProviders.tsx` para preservar compatibilidade com o backend e preferências salvas.

## 2026-12-07 — Fluxo de Agendamento Online do Cliente Final (`/b/[slug]`)

- **Solicitação:** Criar o front-end mobile-first do agendamento online para o cliente final (sem backend de horários ainda), com acesso por celular + senha (suportando parâmetro de auto-cadastro vs. somente cadastrados pelo estabelecimento), ajuste de cadastro do cliente, escolha obrigatória de colaborador na Etapa 1 (sem "Sem preferência"), seleção múltipla de serviços na Etapa 2, agenda de 14 dias na Etapa 3, confirmação na Etapa 4, tela de sucesso e estados extras (skeleton, erro de conexão, horário ocupado e validação inline).
- **Alterações realizadas:**
  - Criado o módulo `frontend/src/modules/agendamento-publico/` (`types`, `utils`, `services` e `components`).
  - Criada a rota pública `frontend/src/app/b/[slug]/page.tsx`.
  - Criada a documentação detalhada em `docs/agendamento-online-cliente.md`.
