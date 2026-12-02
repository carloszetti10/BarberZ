# Barber ERP

SaaS de gestão para barbearias: agenda, clientes, profissionais, serviços e financeiro básico.
Várias barbearias compartilham a mesma aplicação e o mesmo banco PostgreSQL, com dados isolados por empresa (`empresa_id`) e página pública de agendamento (`/b/{slug}`).

## Estrutura do Repositório

```text
BarberZ/
├── backend/
│   ├── src/
│   │   └── BarberERP.Api/          # Monólito modular (.NET 8)
│   │       ├── Compartilhado/      # Exceções, contexto, parâmetros, persistência, auditoria, middlewares
│   │       └── Modulos/            # Módulos de negócio isolados por pasta e namespace
│   └── tests/
│       └── BarberERP.Tests/        # Testes de integração e isolamento (xUnit + Testcontainers)
├── frontend/
│   └── BarberERP.Web/              # Painel em Blazor WebAssembly (.NET 8 + Tailwind)
└── docs/                           # Documentação oficial da arquitetura, dados e decisões
```

## Documentação Principal

- [Arquitetura Oficial](docs/arquitetura.md)
- [Modelo de Dados Geral](docs/modelo-de-dados.md)
- [Requisitos Funcionais](docs/requisitos-funcionais.md)
- [Roadmap Técnico](docs/roadmap-tecnico.md)
- [Registro de Decisões](docs/decisoes/README.md)

## Módulo Inicial em Construção

- [Documentação do Módulo de Autenticação](backend/src/BarberERP.Api/Modulos/Autenticacao/docs/autenticacao.md)
- [Banco de Dados, PostgreSQL e Migrations](backend/src/BarberERP.Api/Compartilhado/docs/banco-de-dados-e-migrations.md)
