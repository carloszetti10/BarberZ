# Modelo de Dados Geral — Barber ERP

Visão de alto nível das tabelas e relacionamentos do sistema.

## Convenções de Banco de Dados

- **Padrão de nomes:** `snake_case` para tabelas, colunas e índices.
- **Chaves primárias:** `long` (`bigint` no PostgreSQL).
- **Valores monetários:** `decimal` (`numeric(12,2)`).
- **Datas e horas:** sempre em UTC (`timestamp with time zone`).
- **Isolamento multiempresa:** toda tabela de dados da barbearia possui `empresa_id`.
- **Separação SaaS × Barbearia:** `administradores_sistema` é totalmente separada de `usuarios` e `usuario_empresa`.

## Diagrama de Relacionamentos (Fundação e Permissões)

```mermaid
erDiagram
    administradores_sistema {
        bigint id PK
        varchar nome
        varchar email UK
        varchar hash_senha
        boolean exige_troca_senha
        boolean ativo
    }

    empresa {
        bigint id PK
        varchar nome
        varchar slug UK
        varchar fuso_horario
        boolean ativa
        bigint plano_id
        timestamptz data_vencimento
    }

    usuario {
        bigint id PK
        varchar nome
        varchar email UK
        varchar telefone
        varchar hash_senha
        boolean exige_troca_senha
        boolean ativo
    }

    usuario_empresa {
        bigint id PK
        bigint usuario_id FK
        bigint empresa_id FK
        bigint grupo_id FK
        boolean ativo
    }

    grupos_permissoes {
        bigint id PK
        bigint empresa_id FK
        varchar nome
    }

    permissoes {
        bigint id PK
        varchar codigo UK
        varchar nome
        varchar modulo
    }

    grupo_permissoes {
        bigint grupo_id FK
        bigint permissao_id FK
    }

    usuario_permissoes {
        bigint id PK
        bigint usuario_empresa_id FK
        bigint permissao_id FK
        boolean permitido
    }

    usuario ||--o{ usuario_empresa : "vinculado"
    empresa ||--o{ usuario_empresa : "possui"
    grupos_permissoes ||--o{ usuario_empresa : "define grupo"
    empresa ||--o{ grupos_permissoes : "configura"
    grupos_permissoes ||--o{ grupo_permissoes : "contem"
    permissoes ||--o{ grupo_permissoes : "atribuida"
    usuario_empresa ||--o{ usuario_permissoes : "excecoes"
    permissoes ||--o{ usuario_permissoes : "sobrescreve"
```

## Visão Geral das Tabelas

| Tabela | Descrição | Escopo |
| --- | --- | --- |
| `administradores_sistema` | Administradores Master do SaaS (independentes das barbearias) | SaaS / Master |
| `empresa` | A barbearia: nome, slug único, fuso horário, ativa, plano e vencimento | Global |
| `usuario` | Usuários das barbearias: nome, e-mail único, telefone, hash da senha, troca obrigatória | Global |
| `usuario_empresa` | Vínculo usuário ↔ empresa, associado a um grupo de permissões | Vínculo |
| `grupos_permissoes` | Grupos de permissões da barbearia (padrão: `Proprietario` e `Barbeiro`) | Empresa |
| `permissoes` | Catálogo global de permissões do sistema (`codigo`, `nome`, `modulo`) | Global |
| `grupo_permissoes` | Relação N↔N entre grupos e permissões | Vínculo |
| `usuario_permissoes` | Exceções individuais (`permitido = true/false`) por `usuario_empresa` | Vínculo |
| `sessao` | Sessões de login (`usuario_id` ou `administrador_sistema_id`, `empresa_id`, hash do token) | Segurança |
| `tentativa_login` | Tentativas de login (hash do e-mail, IP, sucesso ou falha) | Segurança |
| `evento_seguranca` | Trilha de eventos de segurança | Segurança |
| `auditoria` | Quem mudou o quê (JSON antes e depois) | Empresa / SaaS |
| `parametro` | Configurações da barbearia (chave e valor) | Empresa |
| `cliente`, `profissional`, `servico`, `agendamento` | Tabelas de negócio da barbearia (fases seguintes) | Empresa |

## Detalhamento por Módulo

- **Autenticação:** [autenticacao.md](../backend/src/BarberERP.Api/Modulos/Autenticacao/docs/autenticacao.md)
- **Usuários e Permissões:** [usuarios.md](../backend/src/BarberERP.Api/Modulos/Usuarios/docs/usuarios.md)
- **Empresas:** [empresas.md](../backend/src/BarberERP.Api/Modulos/Empresas/docs/empresas.md)
- **Banco de Dados e Migrations:** [banco-de-dados-e-migrations.md](../backend/src/BarberERP.Api/Compartilhado/docs/banco-de-dados-e-migrations.md)
