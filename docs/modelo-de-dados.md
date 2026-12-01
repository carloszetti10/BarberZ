# Modelo de Dados Geral — Barber ERP

Visão de alto nível das tabelas e relacionamentos do sistema. As colunas, tipos e índices de cada tabela são detalhados módulo a módulo na respectiva pasta `docs/` de cada módulo.

## Convenções de Banco de Dados

- **Padrão de nomes:** `snake_case` para tabelas, colunas e índices.
- **Chaves primárias:** `long` (`bigint` no PostgreSQL).
- **Valores monetários:** `decimal` (`numeric(12,2)`).
- **Datas e horas:** sempre armazenadas em UTC (`timestamp with time zone`).
- **Isolamento multiempresa:** toda tabela de dados da barbearia possui `empresa_id` e índices iniciando por `empresa_id` quando aplicável.
- **Exceções ao `empresa_id`:** tabelas globais de segurança e vínculo (`usuario`, `usuario_empresa`, `sessao`, `tentativa_login`, `evento_seguranca`).

## Campos Padrão das Entidades de Negócio

- `id`
- `empresa_id`
- `criado_em`
- `criado_por`
- `atualizado_em`
- `atualizado_por`
- `excluido` / `excluido_em` (exclusão lógica, quando aplicável)

## Visão Geral das Tabelas

| Tabela | Descrição | Escopo |
| --- | --- | --- |
| `empresa` | A barbearia: nome, slug único, fuso horário, ativa | Global |
| `usuario` | Login global: e-mail único e senha com hash | Global |
| `usuario_empresa` | Vínculo usuário ↔ empresa, com o papel (`Proprietario`, `Barbeiro`) | Vínculo |
| `sessao` | Sessões de login: hash do token, empresa ativa, expiração, revogação | Segurança |
| `tentativa_login` | Tentativas de login (hash do e-mail, IP, sucesso ou falha) | Segurança |
| `evento_seguranca` | Trilha de eventos de segurança (login, logout, revogação, troca de senha) | Segurança |
| `auditoria` | Quem mudou o quê (JSON antes e depois) | Empresa |
| `parametro` | Configurações da barbearia (chave e valor) | Empresa |
| `cliente` | Clientes da barbearia | Empresa |
| `profissional` | Barbeiros; `usuario_id` opcional | Empresa |
| `servico` | Nome, duração e preço | Empresa |
| `profissional_servico` | Serviços que cada profissional realiza | Empresa |
| `horario_trabalho` | Dia da semana, início e fim por profissional | Empresa |
| `bloqueio` | Folgas e pausas do profissional | Empresa |
| `agendamento` | Cliente, profissional, início, fim, status e origem (manual ou online) | Empresa |
| `agendamento_servico` | Serviços do agendamento, com preço e duração copiados na hora | Empresa |

## Relacionamentos Principais

- `empresa` `1 → N` `cliente`, `profissional`, `servico`, `agendamento`, `parametro`.
- `usuario` `N ↔ N` `empresa`, por meio de `usuario_empresa`.
- `agendamento` `N → 1` `cliente`, `N → 1` `profissional` e `1 → N` `agendamento_servico`.

## Detalhamento por Módulo

- **Autenticação:** ver [autenticacao.md](../backend/src/BarberERP.Api/Modulos/Autenticacao/docs/autenticacao.md)
