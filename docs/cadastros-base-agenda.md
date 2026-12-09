# Documentação — Cadastros Base do Módulo de Agenda

> **Barber ERP · Versão 1.1 · PostgreSQL · C# / .NET · Monólito Modular · Módulos: `Empresas`, `Usuarios`, `Profissionais`, `Servicos` e `Clientes`**

---

## 1. Objetivo

Este documento descreve os cadastros de base necessários para o módulo de agenda ([agendamentos.md](../backend/src/BarberERP.Api/Modulos/Agendamentos/docs/agendamentos.md)): tabelas, colunas e regras de negócio. Eles pertencem aos seus respectivos módulos, mas a agenda depende diretamente deles.

O sistema é de agendamento em geral: **empresa** é o estabelecimento que utiliza o SaaS (barbearia, salão, clínica, estúdio etc.) e **profissional** é quem realiza os atendimentos.

| Cadastro | Tabela (padrão do projeto) | Status no banco | Usado pela agenda para |
| --- | --- | --- | --- |
| Empresa | `empresa` | Já existe (receberá novos campos) | Isolar os dados e guardar configurações da agenda |
| Usuário | `usuario`, `usuario_empresa` | Já existe | Login e registro de quem alterou um agendamento |
| Profissional | `profissional` | A criar (Fase 2) | Dono da jornada, das exceções e dos agendamentos |
| Serviço | `servico` | A criar (Fase 2) | Definir duração e preço do agendamento |
| Cliente | `cliente` | A criar (Fase 2) | Dono do agendamento |

> Perfis e permissões possuem documentação própria em [usuarios.md](../backend/src/BarberERP.Api/Modulos/Usuarios/docs/usuarios.md).

---

## 2. Convenções (alinhadas ao projeto)

| Item | Padrão adotado no Barber ERP |
| --- | --- |
| Nomes | Português, em `snake_case` (ex.: `id`, `empresa_id`, `criado_em`) |
| Chave primária | `bigint` gerado pelo banco (`long` no C#) — coluna `id` |
| Dinheiro | `numeric(12,2)` (`decimal` no C#) |
| Datas de registro | `timestamptz`, gravadas em UTC (`criado_em`, `atualizado_em`); o frontend converte para o `fuso_horario` da empresa |
| Exclusão | Não se apaga registro já utilizado; usa-se `ativo = false` |
| Isolamento | Toda tabela de negócio implementa `IEntidadeDaEmpresa` (`empresa_id`) com filtro global no `AppDbContext` |
| Auditoria | Feita automaticamente pelo `AuditoriaInterceptor` para entidades que implementam `IAuditavel` |

### Integridade entre empresas
Para impedir que um agendamento vincule um cliente de uma empresa a um profissional de outra, cada tabela de negócio possui uma restrição única composta `(id, empresa_id)` (como já ocorre em `usuario_empresa` e `perfil`). Os relacionamentos do módulo de agenda usam chaves estrangeiras compostas apoiadas nessa restrição.

---

## 3. Diagrama de Relacionamentos

```mermaid
erDiagram
    usuario {
        bigint id PK
        varchar nome
        varchar email UK
        varchar telefone
        varchar hash_senha
        boolean ativo
        timestamptz criado_em
    }

    empresa {
        bigint id PK
        varchar nome
        varchar slug UK
        varchar documento UK
        varchar fuso_horario
        integer intervalo_agendamento_minutos
        integer dias_antecedencia_agendamento
        integer minutos_antecedencia_minima
        boolean ativa
        timestamptz criado_em
    }

    usuario_empresa {
        bigint id PK
        bigint usuario_id FK
        bigint empresa_id FK
        boolean ativo
        timestamptz criado_em
    }

    profissional {
        bigint id PK
        bigint empresa_id FK
        bigint usuario_id FK
        varchar nome
        varchar telefone
        varchar foto_url
        boolean aceita_agendamento_online
        boolean ativo
        timestamptz criado_em
        timestamptz atualizado_em
    }

    servico {
        bigint id PK
        bigint empresa_id FK
        varchar nome
        varchar descricao
        integer duracao_minutos
        numeric valor
        boolean permite_agendamento_online
        boolean ativo
        timestamptz criado_em
        timestamptz atualizado_em
    }

    cliente {
        bigint id PK
        bigint empresa_id FK
        varchar nome
        varchar telefone
        varchar email
        date data_nascimento
        text observacao
        boolean ativo
        timestamptz criado_em
        timestamptz atualizado_em
    }

    usuario ||--o{ usuario_empresa : "vinculado"
    empresa ||--o{ usuario_empresa : "possui"
    empresa ||--o{ profissional : "emprega"
    usuario ||--o| profissional : "acessa (opcional)"
    empresa ||--o{ servico : "oferece"
    empresa ||--o{ cliente : "atende"
```

---

## 4. Tabela `empresa`

Representa cada estabelecimento cadastrado no SaaS (tenant). Já existe no banco e receberá os campos complementares de cadastro/endereço e de configuração da agenda.

### Campos existentes + previstos

| Campo | Tipo | Obrig. | Status | Descrição |
| --- | --- | --- | --- | --- |
| `id` | `bigint` | Sim | Existe | Identificador (PK) |
| `nome` | `varchar(150)` | Sim | Existe | Nome da empresa |
| `slug` | `varchar(100)` | Sim | Existe | Identificador na URL pública (ex.: `studio-bela`) |
| `fuso_horario` | `varchar(60)` | Sim | Existe | Fuso IANA da empresa (ex.: `America/Araguaina`) |
| `ativa` | `boolean` | Sim | Existe | Situação da empresa |
| `cor_primaria` | `varchar(7)` | Não | Existe | Cor de personalização |
| `plano_id` | `bigint` | Não | Existe | Plano contratado |
| `data_vencimento` | `timestamptz` | Não | Existe | Vencimento do plano |
| `criado_em` | `timestamptz` | Sim | Existe | Criação |
| `documento` | `varchar(14)` | Não | Novo | CPF ou CNPJ, somente números |
| `telefone` | `varchar(20)` | Não | Novo | Telefone de contato |
| `email` | `varchar(150)` | Não | Novo | E-mail de contato |
| `cep` | `varchar(8)` | Não | Novo | CEP, somente números |
| `logradouro` | `varchar(150)` | Não | Novo | Rua ou avenida |
| `numero` | `varchar(10)` | Não | Novo | Número |
| `complemento` | `varchar(80)` | Não | Novo | Complemento |
| `bairro` | `varchar(80)` | Não | Novo | Bairro |
| `cidade` | `varchar(80)` | Não | Novo | Cidade |
| `uf` | `char(2)` | Não | Novo | Estado |
| `intervalo_agendamento_minutos` | `integer` | Sim | Novo (Agenda) | Grade de início (`15`, `20` ou `30`; padrão `30`) |
| `dias_antecedencia_agendamento` | `integer` | Sim | Novo (Agenda) | Antecedência máxima em dias (padrão `30`) |
| `minutos_antecedencia_minima` | `integer` | Sim | Novo (Agenda) | Antecedência mínima em minutos (padrão `60`) |
| `atualizado_em` | `timestamptz` | Não | Novo | Última atualização |

**Regras:**
1. `slug` é único (`ux_empresa_slug`), aceita apenas minúsculas, números e hífen, e não deve mudar após divulgado.
2. `nome` não pode ser vazio.
3. `documento`, quando informado, é validado (dígitos verificadores) e único (`CREATE UNIQUE INDEX ux_empresa_documento ON empresa (documento) WHERE documento IS NOT NULL`).
4. `fuso_horario` deve ser um identificador válido da base IANA.
5. Empresa inativa (`ativa = false`) não aparece na página pública e não aceita novos agendamentos.
6. Uma empresa não é apagada, apenas inativada.

---

## 5. Tabela `usuario` (global — já existente)

Guarda as pessoas que acessam o painel do sistema. Um mesmo usuário pode estar vinculado a mais de uma empresa por meio de `usuario_empresa`.

| Campo | Tipo | Obrig. | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | Sim | Identificador (PK) |
| `nome` | `varchar(150)` | Sim | Nome completo |
| `email` | `varchar(200)` | Sim | E-mail de login (`ux_usuario_email`) |
| `telefone` | `varchar(30)` | Não | Telefone |
| `hash_senha` | `varchar(500)` | Sim | Hash da senha |
| `exige_troca_senha` | `boolean` | Sim | Força troca no próximo login |
| `ativo` | `boolean` | Sim | Situação |
| `criado_em` | `timestamptz` | Sim | Criação |

**Regras:**
1. E-mail único sem diferenciar maiúsculas de minúsculas.
2. Senha nunca armazenada em texto puro e nunca retornada pelas APIs.
3. Usuário inativo não consegue autenticar.

---

## 6. Tabela `usuario_empresa` (já existente)

Define a quais empresas o usuário pertence e sustenta os vínculos de perfis e permissões.

| Campo | Tipo | Obrig. | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | Sim | Identificador do vínculo (PK) |
| `usuario_id` | `bigint` | Sim | FK → `usuario.id` |
| `empresa_id` | `bigint` | Sim | FK → `empresa.id` |
| `ativo` | `boolean` | Sim | Situação do vínculo |
| `criado_em` | `timestamptz` | Sim | Criação |
| `atualizado_em` | `timestamptz` | Não | Última atualização |

**Regras:**
1. Único por `(usuario_id, empresa_id)` e possui índice único `(id, empresa_id)`.
2. Vínculo inativo impede o acesso àquela empresa sem afetar as demais empresas do mesmo usuário.
3. Toda empresa precisa de pelo menos um vínculo ativo com perfil de proprietário.
4. O histórico de agendamento referencia `usuario_id`, portanto usuários não são apagados.

---

## 7. Tabela `profissional` (a criar)

Cadastra os profissionais que realizam atendimentos. Cada profissional é dono de jornadas, exceções e agendamentos.

| Campo | Tipo | Obrig. | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | Sim | Identificador (PK) |
| `empresa_id` | `bigint` | Sim | Empresa (FK → `empresa.id`) |
| `usuario_id` | `bigint` | Não | Usuário de login, caso acesse o sistema |
| `nome` | `varchar(150)` | Sim | Nome exibido |
| `telefone` | `varchar(20)` | Não | Telefone |
| `foto_url` | `varchar(300)` | Não | Foto exibida no agendamento online |
| `aceita_agendamento_online` | `boolean` | Sim | Se aparece para o cliente na página pública |
| `ativo` | `boolean` | Sim | Situação |
| `criado_em` | `timestamptz` | Sim | Criação |
| `atualizado_em` | `timestamptz` | Não | Última atualização |

**Regras:**
1. Pertence a uma única empresa (`IEntidadeDaEmpresa`).
2. Se `usuario_id` for informado, o usuário precisa ter vínculo ativo em `usuario_empresa` com a mesma `empresa_id`, e um usuário não pode ser dois profissionais na mesma empresa (`UNIQUE (empresa_id, usuario_id)` quando não nulo).
3. Profissional inativo não recebe novos agendamentos nem aparece na página pública.
4. Antes de inativar, o sistema verifica agendamentos futuros ativos e exige decisão do responsável (nunca cancela silenciosamente).
5. Não é apagado se tiver agendamentos ou jornada: apenas inativado.
6. Índice único `(id, empresa_id)` para suportar chaves estrangeiras compostas na agenda.
7. Os serviços executados ficam na tabela `profissional_servicos`.

---

## 8. Tabela `servico` (a criar)

Cadastra os serviços oferecidos pela empresa. A duração é a base do cálculo de disponibilidade.

| Campo | Tipo | Obrig. | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | Sim | Identificador (PK) |
| `empresa_id` | `bigint` | Sim | Empresa (FK → `empresa.id`) |
| `nome` | `varchar(150)` | Sim | Nome (ex.: `Corte masculino`) |
| `descricao` | `varchar(500)` | Não | Descrição |
| `duracao_minutos` | `integer` | Sim | Tempo de execução |
| `valor` | `numeric(12,2)` | Sim | Preço atual |
| `permite_agendamento_online` | `boolean` | Sim | Se aparece na página pública |
| `ativo` | `boolean` | Sim | Situação |
| `criado_em` | `timestamptz` | Sim | Criação |
| `atualizado_em` | `timestamptz` | Não | Última atualização |

**Regras:**
1. `duracao_minutos > 0` (`CHECK`; sugestão de teto máximo, ex. `<= 480`).
2. `valor >= 0` (`CHECK`).
3. Nome único entre os serviços ativos da mesma empresa (`UNIQUE (empresa_id, nome) WHERE ativo = true`).
4. Alterar preço, nome ou duração não modifica agendamentos antigos (a tabela `agendamentos` guarda snapshot).
5. Serviço inativo não aparece para novos agendamentos.
6. Não é apagado se já tiver sido usado em agendamentos: apenas inativado.
7. Índice único `(id, empresa_id)` para suportar chaves estrangeiras compostas na agenda.

---

## 9. Tabela `cliente` (a criar)

Cadastra quem agenda. Pertence a uma empresa: a mesma pessoa em duas empresas gera dois registros, preservando o isolamento multiempresa.

| Campo | Tipo | Obrig. | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | Sim | Identificador (PK) |
| `empresa_id` | `bigint` | Sim | Empresa (FK → `empresa.id`) |
| `nome` | `varchar(150)` | Sim | Nome |
| `telefone` | `varchar(20)` | Sim | Telefone/WhatsApp, somente dígitos com DDI (ex.: `5563999990000`) |
| `email` | `varchar(150)` | Não | E-mail |
| `data_nascimento` | `date` | Não | Data de nascimento |
| `observacao` | `text` | Não | Observações internas |
| `ativo` | `boolean` | Sim | Situação |
| `criado_em` | `timestamptz` | Sim | Criação |
| `atualizado_em` | `timestamptz` | Não | Última atualização |

**Regras:**
1. Telefone normalizado antes de salvar e único por empresa (`CREATE UNIQUE INDEX ux_cliente_empresa_id_telefone ON cliente (empresa_id, telefone)`), pois identifica o cliente no agendamento público.
2. `nome` e `telefone` são obrigatórios.
3. Cliente inativo não realiza novos agendamentos.
4. Não é apagado se possuir agendamentos: apenas inativado.
5. Dados pessoais (LGPD): armazenar apenas o necessário e permitir anonimização a pedido do titular, mantendo o histórico financeiro e de agenda.
6. Índice único `(id, empresa_id)` para suportar chaves estrangeiras compostas na agenda.

---

## 10. O que a Agenda lê de cada cadastro

| Cadastro | Campos consumidos pela Agenda |
| --- | --- |
| `empresa` | `id`, `fuso_horario`, `intervalo_agendamento_minutos`, `dias_antecedencia_agendamento`, `minutos_antecedencia_minima`, `ativa` |
| `profissional` | `id`, `empresa_id`, `nome`, `ativo`, `aceita_agendamento_online` |
| `servico` | `id`, `empresa_id`, `nome`, `duracao_minutos`, `valor`, `ativo`, `permite_agendamento_online` |
| `cliente` | `id`, `empresa_id`, `nome`, `telefone`, `ativo` |
| `usuario` | `id` (rastreabilidade em `agendamento_historico`) |

---

## 11. Ordem de Implementação

1. Complementar `empresa` (endereço/contato + parâmetros de agenda).
2. Validar/complementar `usuario` e `usuario_empresa` (já existentes).
3. Implementar módulo `Profissionais` (`profissional`).
4. Implementar módulo `Servicos` (`servico`).
5. Implementar módulo `Clientes` (`cliente`).
6. Implementar módulo `Agendamentos`, seguindo a ordem de [agendamentos.md](../backend/src/BarberERP.Api/Modulos/Agendamentos/docs/agendamentos.md).

---

## 12. Pontos em Aberto

- Se o profissional poderá ter preço ou duração customizados por serviço (hoje, não — usa-se o padrão de `servico`).
- Se o cliente terá login próprio com senha no backend (conforme prototipado no frontend `/b/[slug]` em [agendamento-online-cliente.md](./agendamento-online-cliente.md)) ou apenas identificação por telefone.
- Política de anonimização de clientes (LGPD).
- Limite máximo de duração de um serviço (ex.: `480` minutos).
