# Banco de Dados, PostgreSQL e Migrations (`Compartilhado/Persistencia/`)

Este guia documenta as dependências do Entity Framework Core com PostgreSQL, a configuração de conexão, o fluxo de migrations e os cuidados de isolamento multiempresa no `AppDbContext`.

---

## 1. Dependências e Ferramenta CLI

As dependências de persistência já estão configuradas em `backend/src/BarberERP.Api/BarberERP.Api.csproj`:

| Pacote / Ferramenta | Versão | Finalidade |
| --- | --- | --- |
| `Microsoft.EntityFrameworkCore` | `8.0.11` | ORM principal e `AppDbContext` |
| `Microsoft.EntityFrameworkCore.Design` | `8.0.11` | Suporte em tempo de design para gerar/aplicar migrations |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | `8.0.11` | Provedor oficial do EF Core para PostgreSQL |
| `dotnet-ef` (`dotnet-tools.json`) | `8.0.11` | CLI local do Entity Framework Core |

Para garantir que a CLI `dotnet-ef` esteja disponível no ambiente local:

```bash
dotnet tool restore
dotnet ef --version
```

---

## 2. Conexão com o PostgreSQL

A string de conexão padrão fica em `backend/src/BarberERP.Api/appsettings.json` (seção `ConnectionStrings:DefaultConnection`), podendo ser sobrescrita pela variável de ambiente `ConnectionStrings__DefaultConnection`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=barber_erp;Username=barber;Password=barber_dev_password"
}
```

### Opções de banco em desenvolvimento

1. **Docker Compose** (`docker-compose.yml` na raiz): sobe o serviço `postgres:16-alpine` na porta `5432` com o banco `barber_erp`, usuário `barber` e senha `barber_dev_password`.
2. **PostgreSQL local (Windows/Linux)**: serviço PostgreSQL 16 rodando na porta `5432`, apontado via `appsettings.json` ou `ConnectionStrings__DefaultConnection`.

Para inspecionar o contexto e confirmar em qual banco e servidor a API está conectada:

```bash
dotnet ef dbcontext info --project backend/src/BarberERP.Api --startup-project backend/src/BarberERP.Api
```

---

## 3. Fluxo de Migrations

```mermaid
flowchart LR
    Model["Alteração em Models / Configuration"] --> Check["has-pending-model-changes"]
    Check --> Add["dotnet ef migrations add NomeDaMigration"]
    Add --> Update["dotnet ef database update"]
    Update --> DB["Tabelas atualizadas no PostgreSQL"]
```

### Comandos principais (executados a partir da raiz do repositório)

- **Listar migrations e status no banco:**
  ```bash
  dotnet ef migrations list --project backend/src/BarberERP.Api --startup-project backend/src/BarberERP.Api
  ```
- **Verificar se há alterações de modelo sem migration:**
  ```bash
  dotnet ef migrations has-pending-model-changes --project backend/src/BarberERP.Api --startup-project backend/src/BarberERP.Api
  ```
- **Criar uma nova migration:**
  ```bash
  dotnet ef migrations add NomeDaMigration --project backend/src/BarberERP.Api --startup-project backend/src/BarberERP.Api --output-dir Compartilhado/Persistencia/Migrations
  ```
- **Aplicar migrations pendentes no PostgreSQL:**
  ```bash
  dotnet ef database update --project backend/src/BarberERP.Api --startup-project backend/src/BarberERP.Api
  ```

### Migrations aplicadas na Fundação

| Migration | Tabelas criadas/alteradas |
| --- | --- |
| `20261201195355_Inicial` | `auditoria`, `empresa`, `evento_seguranca`, `sessao`, `tentativa_login`, `usuario`, `usuario_empresa` |
| `20261201200600_AdicionarAdmSistema` | `administradores_sistema` e vínculo `administrador_sistema_id` em `sessao` |
| `20261201201141_SeparacaoMasterEPermissoes` | `grupos_permissoes`, `permissoes`, `grupo_permissoes`, `usuario_permissoes` e `grupo_id` em `usuario_empresa` |

---

## 4. Isolamento Multiempresa e `AdmSistema`

- O `AppDbContext` aplica filtro global por `EmpresaId` apenas quando há usuário de barbearia autenticado (`Proprietario` ou `Barbeiro`).
- Usuários `AdmSistema` atuam no nível da plataforma (sem `EmpresaId` na sessão). Por isso:
  - `AppDbContext`, `IsolamentoEmpresaInterceptor`, `AuditoriaInterceptor`, `TratadorGlobalExcecoes` e o middleware de log em `Program.cs` verificam o papel antes de acessar `IUsuarioLogado.EmpresaId`.
  - `GrupoPermissao` e `GrupoPermissaoItem` compartilham filtro global consistente para evitar inconsistências em relacionamentos obrigatórios.
