# Barber ERP — Arquitetura Oficial

**Versão 1.3 · Novembro de 2026 · Status: decisões fechadas, pronto para modelagem de dados**

## 1. Resumo

O Barber ERP é um SaaS de gestão para barbearias: agenda, clientes, profissionais, serviços e financeiro básico. Várias barbearias compartilham a mesma aplicação e o mesmo banco, com dados isolados por empresa. Cada barbearia tem uma página pública de agendamento (`/b/{slug}`).

Direção: desenvolver rápido, manter organizado e evoluir sem reconstruir.

## 2. Stack

- **Frontend:** Blazor WebAssembly (.NET 8) + Tailwind CSS (decisão atualizada na ADR 0002)
- **Backend:** C# / ASP.NET Core em .NET 8 (API REST documentada com Swagger)
- **Banco:** PostgreSQL
- **ORM:** Entity Framework Core
- **Infra:** Docker
- **Log técnico:** Serilog
- **Testes:** xUnit + Testcontainers (PostgreSQL real)

## 3. Arquitetura: monólito modular

Uma única aplicação backend, um único projeto `.csproj`, com módulos separados por pasta e namespace. Sem microsserviços e sem mensageria nesta fase.

```text
BarberERP/
├── backend/src/BarberERP.Api/
│   ├── Program.cs
│   ├── Compartilhado/
│   │   ├── Excecoes/       AplicacaoExcecao, InfraestruturaExcecao, TratadorGlobalExcecoes
│   │   ├── Contexto/       IUsuarioLogado, UsuarioLogado
│   │   ├── Parametros/     IParametroService, ParametroService, CatalogoParametros
│   │   ├── Autenticacao/
│   │   ├── Persistencia/   AppDbContext, interceptors
│   │   ├── Auditoria/
│   │   ├── Middlewares/    proteção CSRF, contexto de log
│   │   ├── Comandos/       criar-proprietario
│   │   └── Comum/          ResultadoPaginadoDto, FiltroPaginadoDto
│   └── Modulos/
│       ├── Empresas/
│       ├── Usuarios/
│       ├── Autenticacao/
│       ├── Clientes/
│       ├── Profissionais/
│       ├── Servicos/
│       ├── Agendamentos/
│       └── Financeiro/
├── frontend/
└── docs/
```

## 4. Padrão de módulo

### Fluxo entre as camadas (Regra de Ouro)

```mermaid
flowchart LR
    HTTP["Requisição HTTP"] --> Ctrl["Controller (Só HTTP e DTO)"]
    Ctrl --> Svc["Service (Regras de negócio e IUsuarioLogado)"]
    Svc --> Repo["Repository (Único que fala com AppDbContext)"]
    Repo --> DB["PostgreSQL (Filtro por EmpresaId automático)"]
    Svc -. "Precisa de outro módulo?" .-> OutroSvc["OutroService (Somente via Interface)"]
```

Exemplo tomando `Clientes` como referência:

```text
Clientes/
├── Controllers/     ClienteController.cs
├── Services/        IClienteService.cs, ClienteService.cs
├── Repositories/    IClienteRepository.cs, ClienteRepository.cs
├── Models/          Cliente.cs
├── Dtos/            CriarClienteDto.cs, AtualizarClienteDto.cs, ClienteDto.cs, FiltroClienteDto.cs
├── Configuracoes/   ClienteConfiguration.cs (EF Core)
└── docs/            clientes.md
```

### Regras dos módulos

- Cada módulo tem as pastas acima; outras (`Enums`, `Validadores`) só quando houver necessidade.
- `Service` e `Repository` em todo módulo, cada um com interface e implementação, registrados por injeção de dependência.
- `Controller` só trata HTTP: recebe o DTO, chama o `Service` e devolve a resposta; sem regra de negócio.
- `Service` concentra as regras de negócio, as validações e a conversão entre Model e DTO; usa `IUsuarioLogado` quando precisa do usuário ou da empresa. Nunca acessa o `AppDbContext`.
- `Repository` é o único ponto do módulo que fala com o banco (`AppDbContext`): busca por id, listagem, busca paginada, inclusão, alteração e exclusão. O filtro por `EmpresaId` é automático.
- `Models` são as entidades do módulo e nunca saem pela API; a API trabalha somente com DTOs.
- DTOs padrão de cada módulo: `CriarXDto`, `AtualizarXDto`, `XDto` e `FiltroXDto`.
- Um módulo nunca acessa o `Repository` nem os `Models` de outro; usa apenas a interface do `Service` dele.
- Comunicação entre módulos é interna (chamada de método), sem HTTP.

## 5. Convenções e decisões fechadas

| Tema | Decisão |
| --- | --- |
| Estrutura do módulo | Enxuta, pastas por tipo (`Controllers`, `Services`, `Repositories`, `Models`, `Dtos`, `Configuracoes`, `docs`) |
| DbContext | Um só (`AppDbContext`), com configurações separadas por módulo |
| IDs | `long` |
| Dinheiro | `decimal` (`numeric(12,2)`) |
| Autenticação | Sessão em cookie `HttpOnly` (`barber_sessao`), token com hash SHA-256 na tabela `sessao` |
| Usuário × empresas | Tabela `usuario_empresa` com papel; empresa ativa fixa no login |
| Fuso horário | UTC no banco; fuso da barbearia nas telas |
| Auditoria | Interceptor automático do EF Core |
| Parâmetros | Duas camadas: `appsettings` + tabela `parametro` no banco |
| Nomenclatura | Domínio em português, sem acentos; termos técnicos em inglês (`Controller`, `Service`, `Repository`, `Dto`) |
| Código legível | Nomes de classes, métodos, parâmetros e variáveis autoexplicativos em português, com comentários claros |

## 6. Multiempresa, Auditoria e Segurança

- **Multiempresa:** Banco único compartilhado; toda tabela de dados da barbearia tem `empresa_id`. Global query filter do EF Core aplica o filtro automaticamente via `IUsuarioLogado`. Gravação em outra empresa é bloqueada por interceptor.
- **Auditoria:** Entidades marcadas com `IAuditavel` têm alterações gravadas automaticamente na tabela `auditoria`. Segredos e tokens são mascarados (`***`).
- **Autenticação e CSRF:** Cookie `HttpOnly` (`barber_sessao`), `SameSite=Lax`, `Secure` fora de desenvolvimento. Requisições de escrita (`POST`, `PUT`, `PATCH`, `DELETE`) em `/api` exigem o cabeçalho `X-Requested-With: BarberERP`.
