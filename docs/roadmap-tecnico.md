# Roadmap Técnico — Barber ERP

O desenvolvimento segue entrega **incremental e vertical por módulo** (banco, backend e frontend de cada módulo), nunca construindo o banco inteiro antes da aplicação.

## Fase 1 — Esqueleto Inicial e Fundação

1. Estrutura de pastas (`backend/`, `frontend/`, `docs/`), documentação inicial e `README.md`.
2. `docker-compose` com PostgreSQL.
3. Projeto `BarberERP.Api` (.NET 8) com Swagger, Serilog, `AppDbContext` (snake_case) e rota `/health`.
4. Tratamento global de exceções (`AplicacaoExcecao`, `InfraestruturaExcecao`, `TratadorGlobalExcecoes`).
5. **Módulo Autenticação + Contexto (`IUsuarioLogado`):** login por cookie `HttpOnly`, sessões, proteção CSRF, bloqueio por tentativas e rastro de segurança.
6. Módulos **Empresas** e **Usuários** + comando `criar-admsistema` (que cria o `AdmSistema` para gerenciar barbearias e usuários `Proprietario` e `Barbeiro`).
7. Filtro global por `EmpresaId`, auditoria automática (`IAuditavel`) e parâmetros (`CatalogoParametros`, `IParametroService`).
8. Projeto de testes (`BarberERP.Tests`) com xUnit + Testcontainers e teste obrigatório de isolamento entre empresas.
9. Frontend Blazor WebAssembly com componentes reutilizáveis, tema claro/escuro e tela de login funcional.

## Fase 2 — Cadastros Base

1. **Clientes** (módulo de referência para paginação, busca e padrão CRUD).
2. **Serviços**.
3. **Profissionais** (incluindo `profissional_servico`).

## Fase 3 — Agenda

1. Horários de trabalho e bloqueios por profissional.
2. Agendamento manual com exclusion constraint no PostgreSQL.
3. Página pública `/b/{slug}` com rate limiting.

## Fase 4 — Pós-MVP

- Financeiro básico, dashboard, comissões, estoque, WhatsApp, pagamentos online e assinaturas.
