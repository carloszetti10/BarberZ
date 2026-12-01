# Requisitos Funcionais — Barber ERP (MVP)

## 1. Fundação e Autenticação

- **RF01 — Autenticação por sessão:** Permitir login com e-mail e senha usando cookie `HttpOnly` (`barber_sessao`).
- **RF02 — Seleção de barbearia no login:** Quando o usuário estiver vinculado a mais de uma barbearia ativa, retornar a lista de empresas para escolha e concluir o login com a `empresaId` selecionada.
- **RF03 — Proteção contra força bruta:** Bloquear temporariamente após 5 falhas em 15 minutos para o mesmo e-mail e limitar a 10 tentativas por minuto por IP. A mensagem de erro deve ser genérica.
- **RF04 — Gestão de sessões:** Permitir que o usuário autenticado liste suas sessões ativas, encerre uma sessão específica ou encerre todas as sessões.
- **RF05 — Troca de senha:** Permitir troca de senha (mínimo 8 caracteres com letras e números), encerrando automaticamente todas as outras sessões ativas.
- **RF06 — Contexto do usuário logado:** Expor dados do usuário logado (`/api/autenticacao/eu`), incluindo empresa ativa e papel (`AdmSistema`, `Proprietario` ou `Barbeiro`).
- **RF07 — Primeiro acesso Master (CLI/Comando):** Comando `criar-admsistema` cria o Administrador Master em `administradores_sistema` (tabela separada das barbearias), com troca obrigatória de senha no primeiro acesso, acesso exclusivo em `/admin` e suporte futuro a 2FA.
- **RF07.1 — Criação de barbearia e proprietário pelo Master:** Pelo painel `/admin`, o Master cria a barbearia e o primeiro `Proprietario` com senha provisória; no primeiro acesso o proprietário define sua senha definitiva.
- **RF07.2 — Grupos de permissões e exceções individuais:** Grupos padrão (`Proprietario` e `Barbeiro`) personalizáveis pelo proprietário, além de exceções individuais em `usuario_permissoes`.

## 2. Cadastros (Fase 2 do MVP)

- **RF08 — Clientes:** Cadastro, edição, listagem paginada, busca e exclusão lógica (módulo de referência).
- **RF09 — Serviços:** Cadastro de serviços com nome, duração e preço.
- **RF10 — Profissionais:** Cadastro de barbeiros, vínculo opcional com usuário e associação aos serviços que realiza.

## 3. Agenda e Página Pública (Fase 3 do MVP)

- **RF11 — Horários de trabalho e bloqueios:** Configuração de jornada semanal, folgas e pausas por profissional.
- **RF12 — Agendamento manual:** Criação, edição e cancelamento de agendamentos no painel, com prevenção de conflito no código e no banco.
- **RF13 — Página pública (`/b/{slug}`):** Agendamento online para clientes da barbearia sem necessidade de login administrativo.

## 4. Evolução Pós-MVP

- Financeiro básico (pagamentos, formas de pagamento, despesas), dashboard, comissões, estoque, notificações WhatsApp, pagamentos online e assinaturas.
