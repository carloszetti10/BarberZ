# Documentação — Módulo de Agenda e Agendamentos

> **Barber ERP · Versão 1.1 · PostgreSQL · C# / .NET · Monólito Modular · Módulo: `Agendamentos`**

---

## 1. Objetivo do Módulo

O módulo de agenda gerencia a disponibilidade dos profissionais e permite que os clientes realizem agendamentos online (e internos pelo estabelecimento).

O proprietário da empresa configura o funcionamento do estabelecimento e a jornada de cada profissional. Com base nessas regras, o backend calcula automaticamente os horários disponíveis considerando:

- Funcionamento semanal do estabelecimento (`estabelecimento_horarios`).
- Exceções pontuais do estabelecimento (`estabelecimento_excecoes`).
- Jornada semanal de trabalho de cada profissional (`agenda_regras`).
- Intervalos recorrentes das jornadas (`agenda_intervalos`).
- Bloqueios e disponibilidades extras dos profissionais (`agenda_excecoes`).
- Duração dos serviços (`servico` / `profissional_servicos`).
- Agendamentos ativos existentes (`agendamentos`).
- Antecedência mínima e máxima permitidas (configuradas em `empresa`).

O estabelecimento não precisa cadastrar horários livres todos os dias: o sistema usa regras recorrentes e calcula a disponibilidade sob demanda conforme a data consultada.

---

## 2. Decisões do Projeto

Os valores de intervalo e antecedência não são fixos no código: cada estabelecimento define os seus. O sistema apenas fornece valores iniciais ao cadastrar a `empresa`.

| Configuração | Decisão |
| --- | --- |
| Intervalo entre horários | Definido pela empresa (um valor geral para todos os profissionais) |
| Valor inicial do intervalo | `30` minutos (padrão ao cadastrar; a empresa pode alterar) |
| Opções de intervalo | Definida pela empresa; valor inicial `15`, `20` ou `30` minutos |
| Antecedência máxima | Definida pela empresa; valor inicial de `30` dias |
| Antecedência mínima | Definida pela empresa; valor inicial de `60` minutos |
| Intervalos de almoço | Recorrentes, vinculados à regra semanal |
| Jornada dos profissionais | Individual por profissional |
| Funcionamento do estabelecimento | Configuração semanal |
| Disponibilidade | Calculada pelo backend (não pré-gerada em banco) |
| Agendamentos | Registrados no banco de dados |
| Isolamento multiempresa | Toda tabela operacional possui `empresa_id` |

### 2.1. Intervalo entre horários
A empresa define um intervalo geral compartilhado por todos os profissionais, representando a distância entre os possíveis horários de início (ex. com 30 min: `08:00`, `08:30`, `09:00`, `09:30`).

O intervalo **não** é a duração do serviço:

| Serviço | Duração |
| --- | --- |
| Corte masculino | 30 minutos |
| Barba | 20 minutos |
| Corte + barba | 50 minutos |

Um serviço iniciado às `08:00` com duração de `50` minutos termina às `08:50`.

### 2.2. Intervalos de almoço
São regras recorrentes vinculadas à jornada semanal do profissional (ex.: segunda a quarta, `12:00` às `13:00`). Para alterar o almoço em uma data específica, utiliza-se uma exceção em `agenda_excecoes`.

### 2.3. Antecedência para agendamento
- **Máxima:** quantos dias à frente o cliente pode agendar (inicial: `30` dias). A contagem usa a **data local da empresa** (`fuso_horario`), não UTC.
- **Mínima:** com quantos minutos de antecedência mínima o cliente pode reservar (inicial: `60` minutos). Horários que começam antes de `agora + antecedência mínima` não são oferecidos.

O backend valida ambos os limites em toda tentativa de agendamento.

### 2.4. Grade de horários
Os horários de início são sempre múltiplos do intervalo configurável, contados a partir de `00:00` local. Como `15`, `20` e `30` dividem `60`, a grade sempre cai nas horas cheias. Se a jornada começa às `09:10` e o intervalo é `15` minutos, o primeiro horário oferecido é `09:15`.

### 2.5. Dia da semana
O campo `dia_semana` segue o padrão ISO: `1` = segunda, `2` = terça, ..., `7` = domingo. Como o `DayOfWeek` do .NET usa `0` a `6` (`0` = domingo), o backend deve converter antes de consultar ou validar.

---

## 3. Organização e Diagrama das Tabelas

Seguindo as convenções do projeto (`snake_case`, chave primária `id` `bigint`, `empresa_id` para isolamento multiempresa e datas em `timestamptz`):

- **Configurações da empresa / estabelecimento:** `empresa` (já existente), `estabelecimento_horarios`, `estabelecimento_excecoes`
- **Configurações dos profissionais:** `agenda_regras`, `agenda_intervalos`, `agenda_excecoes`, `profissional_servicos`
- **Operações de agendamento:** `agendamentos`, `agendamento_historico`

```mermaid
erDiagram
    empresa {
        bigint id PK
        varchar nome
        varchar slug UK
        varchar fuso_horario
        integer intervalo_agendamento_minutos
        integer dias_antecedencia_agendamento
        integer minutos_antecedencia_minima
    }

    estabelecimento_horarios {
        bigint id PK
        bigint empresa_id FK
        smallint dia_semana
        time hora_inicio
        time hora_fim
        boolean ativo
    }

    estabelecimento_excecoes {
        bigint id PK
        bigint empresa_id FK
        date data
        time hora_inicio
        time hora_fim
        varchar tipo
        varchar motivo
        timestamptz criado_em
    }

    profissional {
        bigint id PK
        bigint empresa_id FK
    }

    servico {
        bigint id PK
        bigint empresa_id FK
    }

    cliente {
        bigint id PK
        bigint empresa_id FK
    }

    profissional_servicos {
        bigint empresa_id FK
        bigint profissional_id PK,FK
        bigint servico_id PK,FK
        boolean ativo
    }

    agenda_regras {
        bigint id PK
        bigint empresa_id FK
        bigint profissional_id FK
        smallint dia_semana
        time hora_inicio
        time hora_fim
        date data_inicio_vigencia
        date data_fim_vigencia
        boolean ativo
        timestamptz criado_em
    }

    agenda_intervalos {
        bigint id PK
        bigint empresa_id FK
        bigint regra_id FK
        time hora_inicio
        time hora_fim
    }

    agenda_excecoes {
        bigint id PK
        bigint empresa_id FK
        bigint profissional_id FK
        date data
        time hora_inicio
        time hora_fim
        varchar tipo
        varchar motivo
        timestamptz criado_em
    }

    agendamentos {
        bigint id PK
        bigint empresa_id FK
        bigint cliente_id FK
        bigint profissional_id FK
        bigint servico_id FK
        timestamptz data_inicio
        timestamptz data_fim
        integer duracao_minutos
        numeric valor
        varchar nome_servico
        varchar status
        timestamptz data_expiracao
        text observacao
        timestamptz criado_em
        timestamptz atualizado_em
    }

    agendamento_historico {
        bigint id PK
        bigint empresa_id FK
        bigint agendamento_id FK
        varchar status_anterior
        varchar status_novo
        varchar origem
        bigint usuario_id
        varchar motivo
        timestamptz criado_em
    }

    empresa ||--o{ estabelecimento_horarios : "define"
    empresa ||--o{ estabelecimento_excecoes : "possui"
    empresa ||--o{ profissional : "emprega"
    empresa ||--o{ servico : "oferece"
    empresa ||--o{ cliente : "atende"
    empresa ||--o{ agendamentos : "registra"

    profissional ||--o{ agenda_regras : "possui"
    agenda_regras ||--o{ agenda_intervalos : "contem"
    profissional ||--o{ agenda_excecoes : "possui"
    profissional ||--o{ profissional_servicos : "executa"
    servico ||--o{ profissional_servicos : "vinculado"

    cliente ||--o{ agendamentos : "solicita"
    profissional ||--o{ agendamentos : "atende"
    servico ||--o{ agendamentos : "referencia"
    agendamentos ||--o{ agendamento_historico : "registra"
```

---

## 4. Tabela `empresa` (alterações)

A tabela `empresa` já existe no banco (com `fuso_horario`, `nome`, `slug`, `ativa`, etc.). Serão adicionadas apenas as configurações gerais da agenda:

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `intervalo_agendamento_minutos` | `integer` | Intervalo entre possíveis inícios (inicial: `30`) |
| `dias_antecedencia_agendamento` | `integer` | Máximo de dias à frente para reservar (inicial: `30`) |
| `minutos_antecedencia_minima` | `integer` | Antecedência mínima em minutos (inicial: `60`) |

```sql
ALTER TABLE empresa
    ADD COLUMN intervalo_agendamento_minutos INTEGER NOT NULL DEFAULT 30,
    ADD COLUMN dias_antecedencia_agendamento INTEGER NOT NULL DEFAULT 30,
    ADD COLUMN minutos_antecedencia_minima   INTEGER NOT NULL DEFAULT 60,
    ADD CONSTRAINT ck_empresa_intervalo CHECK (intervalo_agendamento_minutos IN (15, 20, 30)),
    ADD CONSTRAINT ck_empresa_antec_max CHECK (dias_antecedencia_agendamento BETWEEN 1 AND 365),
    ADD CONSTRAINT ck_empresa_antec_min CHECK (minutos_antecedencia_minima >= 0);
```

> Alterar o intervalo ou a antecedência afeta as próximas consultas de disponibilidade, mas **não** altera agendamentos já realizados.

---

## 5. Tabela `estabelecimento_horarios`

Guarda os dias e horários de funcionamento semanal do estabelecimento (não representa a jornada individual dos profissionais). Uma empresa pode ter mais de um período no mesmo dia (ex.: `08:00–12:00` e `13:00–19:00`).

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `id` | `bigint` | Identificador (PK) |
| `empresa_id` | `bigint` | Estabelecimento (FK → `empresa.id`) |
| `dia_semana` | `smallint` | Dia da semana (`1` a `7`, ISO) |
| `hora_inicio` | `time` | Abertura do período |
| `hora_fim` | `time` | Fechamento do período |
| `ativo` | `boolean` | Situação do horário |

**Regras:**
1. `dia_semana BETWEEN 1 AND 7` (`CHECK`).
2. `hora_inicio < hora_fim` (`CHECK`).
3. Sem períodos sobrepostos para a mesma empresa e dia (restrição de exclusão ou validação transacional).
4. O funcionamento do estabelecimento é o teto da disponibilidade dos profissionais.
5. Alterar a rotina semanal não cancela agendamentos existentes silenciosamente.

---

## 6. Tabela `estabelecimento_excecoes`

Registra alterações pontuais no funcionamento do estabelecimento (feriados, fechamentos antecipados, aberturas extras), sem alterar a configuração semanal.

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `id` | `bigint` | Identificador (PK) |
| `empresa_id` | `bigint` | Estabelecimento (FK → `empresa.id`) |
| `data` | `date` | Data da exceção |
| `hora_inicio` | `time` | Início do período (`NULL` = dia inteiro) |
| `hora_fim` | `time` | Fim do período (`NULL` = dia inteiro) |
| `tipo` | `varchar(30)` | `BLOQUEIO` ou `DISPONIBILIDADE_EXTRA` |
| `motivo` | `varchar(200)` | Justificativa |
| `criado_em` | `timestamptz` | Data de criação |

**Regras:**
1. Horários nulos aplicam a exceção ao dia inteiro.
2. `hora_inicio` e `hora_fim` devem ser ambos nulos ou ambos preenchidos, com `hora_inicio < hora_fim` (`CHECK`).
3. `tipo IN ('BLOQUEIO', 'DISPONIBILIDADE_EXTRA')` (`CHECK`).
4. `DISPONIBILIDADE_EXTRA` do estabelecimento não implica automaticamente que os profissionais trabalham: cada profissional ainda precisa de jornada ou exceção compatível.

---

## 7. Tabela `agenda_regras`

Guarda a jornada semanal de cada profissional. Cada registro é um período de trabalho em um dia da semana com período de vigência.

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `id` | `bigint` | Identificador (PK) |
| `empresa_id` | `bigint` | Estabelecimento (FK → `empresa.id`) |
| `profissional_id` | `bigint` | Profissional (FK composta → `profissional.(id, empresa_id)`) |
| `dia_semana` | `smallint` | Dia da semana (`1` a `7`, ISO) |
| `hora_inicio` | `time` | Início da jornada |
| `hora_fim` | `time` | Fim da jornada |
| `data_inicio_vigencia` | `date` | Início da validade |
| `data_fim_vigencia` | `date` | Fim da validade (`NULL` = sem data de encerramento) |
| `ativo` | `boolean` | Situação da regra |
| `criado_em` | `timestamptz` | Data de criação |

**Regras:**
1. Cada regra pertence a um profissional da mesma empresa.
2. `hora_inicio < hora_fim` e `dia_semana BETWEEN 1 AND 7` (`CHECK`).
3. Regras antigas não são apagadas: encerra-se `data_fim_vigencia` e cria-se nova regra preservando histórico.
4. Não pode haver regras conflitantes para o mesmo profissional, dia e vigência (restrição de exclusão com `daterange` + `int4range` ou validação transacional).
5. Antes de aplicar mudança de jornada, o sistema verifica agendamentos incompatíveis e exige decisão do responsável.

---

## 8. Tabela `agenda_intervalos`

Guarda as pausas recorrentes dos profissionais, vinculadas a uma regra de jornada (`agenda_regras`).

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `id` | `bigint` | Identificador (PK) |
| `empresa_id` | `bigint` | Estabelecimento (FK → `empresa.id`) |
| `regra_id` | `bigint` | Regra de jornada (FK composta → `agenda_regras.(id, empresa_id)`) |
| `hora_inicio` | `time` | Início da pausa |
| `hora_fim` | `time` | Fim da pausa |

**Regras:**
1. O intervalo deve estar contido dentro da jornada da regra correspondente.
2. `hora_inicio < hora_fim` (`CHECK`).
3. Sem sobreposição dentro da mesma regra.
4. Intervalos se aplicam apenas à jornada regular; `DISPONIBILIDADE_EXTRA` é uma janela específica e não herda pausas.

---

## 9. Tabela `agenda_excecoes`

Registra alterações pontuais na disponibilidade de um profissional, sem modificar a regra semanal.

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `id` | `bigint` | Identificador (PK) |
| `empresa_id` | `bigint` | Estabelecimento (FK → `empresa.id`) |
| `profissional_id` | `bigint` | Profissional (FK composta → `profissional.(id, empresa_id)`) |
| `data` | `date` | Data da exceção |
| `hora_inicio` | `time` | Início (`NULL` = dia inteiro) |
| `hora_fim` | `time` | Fim (`NULL` = dia inteiro) |
| `tipo` | `varchar(30)` | `BLOQUEIO` ou `DISPONIBILIDADE_EXTRA` |
| `motivo` | `varchar(200)` | Justificativa |
| `criado_em` | `timestamptz` | Data de criação |

**Regras:**
1. Horários nulos representam o dia inteiro; início e fim são ambos nulos ou ambos preenchidos (`CHECK`).
2. `tipo IN ('BLOQUEIO', 'DISPONIBILIDADE_EXTRA')` (`CHECK`).
3. Bloqueios prevalecem sobre a jornada normal.
4. `DISPONIBILIDADE_EXTRA` do profissional deve respeitar o funcionamento do estabelecimento.
5. Antes de salvar um bloqueio, o sistema verifica agendamentos existentes no período.

---

## 10. Tabela `profissional_servicos`

Define quais serviços cada profissional executa.

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `empresa_id` | `bigint` | Estabelecimento |
| `profissional_id` | `bigint` | Profissional (PK composta, FK composta → `profissional.(id, empresa_id)`) |
| `servico_id` | `bigint` | Serviço (PK composta, FK composta → `servico.(id, empresa_id)`) |
| `ativo` | `boolean` | Situação do vínculo |

---

## 11. Tabela `agendamentos`

Guarda as reservas efetivamente realizadas, com **snapshot** de duração, valor e nome do serviço no momento da reserva.

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `id` | `bigint` | Identificador (PK) |
| `empresa_id` | `bigint` | Estabelecimento (FK → `empresa.id`) |
| `cliente_id` | `bigint` | Cliente (FK composta → `cliente.(id, empresa_id)`) |
| `profissional_id` | `bigint` | Profissional (FK composta → `profissional.(id, empresa_id)`) |
| `servico_id` | `bigint` | Serviço (FK composta → `servico.(id, empresa_id)`) |
| `data_inicio` | `timestamptz` | Início em UTC |
| `data_fim` | `timestamptz` | Final em UTC |
| `duracao_minutos` | `integer` | Duração registrada no momento da reserva |
| `valor` | `numeric(12,2)` | Preço registrado no momento da reserva |
| `nome_servico` | `varchar(150)` | Nome histórico do serviço |
| `status` | `varchar(20)` | `PENDENTE`, `CONFIRMADO`, `CONCLUIDO`, `CANCELADO`, `NAO_COMPARECEU` |
| `data_expiracao` | `timestamptz` | Prazo de expiração quando `PENDENTE` (`NULL` nos demais) |
| `observacao` | `text` | Observações |
| `criado_em` | `timestamptz` | Criação |
| `atualizado_em` | `timestamptz` | Última atualização |

### Status e ocupação da agenda

| Status | Significado | Ocupa a agenda? |
| --- | --- | --- |
| `PENDENTE` | Aguardando confirmação | Sim |
| `CONFIRMADO` | Agendamento confirmado | Sim |
| `CONCLUIDO` | Serviço realizado | Sim |
| `CANCELADO` | Agendamento cancelado | Não |
| `NAO_COMPARECEU` | Cliente não compareceu | Não |

### Prevenção de sobreposição no banco (PostgreSQL GiST)

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;

ALTER TABLE agendamentos
    ADD CONSTRAINT ex_agendamentos_sem_sobreposicao
    EXCLUDE USING gist (
        profissional_id WITH =,
        tstzrange(data_inicio, data_fim, '[)') WITH &&
    )
    WHERE (status IN ('PENDENTE', 'CONFIRMADO', 'CONCLUIDO'));
```

O intervalo `[)` tem fim exclusivo: um agendamento que termina às `09:30` não conflita com outro que começa às `09:30`.

---

## 12. Tabela `agendamento_historico`

Registra todas as alterações de status dos agendamentos e quem as realizou.

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `id` | `bigint` | Identificador (PK) |
| `empresa_id` | `bigint` | Estabelecimento (FK → `empresa.id`) |
| `agendamento_id` | `bigint` | Agendamento (FK composta → `agendamentos.(id, empresa_id)`) |
| `status_anterior` | `varchar(20)` | Status anterior |
| `status_novo` | `varchar(20)` | Novo status |
| `origem` | `varchar(20)` | `CLIENTE`, `PROPRIETARIO`, `FUNCIONARIO`, `PROFISSIONAL` ou `SISTEMA` |
| `usuario_id` | `bigint` | Responsável (`NULL` quando `SISTEMA` ou cliente sem usuário interno) |
| `motivo` | `varchar(250)` | Justificativa |
| `criado_em` | `timestamptz` | Data da alteração |

---

## 13. Cálculo da Disponibilidade

O cálculo é feito sob demanda no backend usando a seguinte fórmula de precedência:

> **Disponível** = `(jornada do profissional + extras do profissional)` ∩ `(funcionamento da empresa + extras da empresa)` − `bloqueios da empresa` − `bloqueios do profissional` − `intervalos recorrentes` − `agendamentos ativos`

```mermaid
flowchart TD
    A["Entrada: empresa, serviço, profissional, data"] --> B{"Data dentro da<br/>antecedência máxima?"}
    B -- Não --> Z["Retorna lista vazia / erro de limite"]
    B -- Sim --> C["1. Busca funcionamento semanal da empresa<br/>+ exceções da empresa na data"]
    C --> D["2. Busca regra semanal vigente do profissional<br/>- intervalos recorrentes"]
    D --> E["3. Aplica exceções do profissional<br/>(bloqueios e extras)"]
    E --> F["4. Faz interseção: janela do profissional<br/>∩ janela aberta da empresa"]
    F --> G["5. Subtrai agendamentos ativos<br/>(PENDENTE, CONFIRMADO, CONCLUIDO)"]
    G --> H["6. Gera grade de horários múltiplos<br/>do intervalo da empresa"]
    H --> I["7. Descarta horários &lt; agora + antecedência mínima<br/>e onde a duração do serviço não cabe"]
    I --> J["Retorna horários disponíveis"]
```

---

## 14. Fluxos Principais (Proprietário, Cliente e Concorrência)

### Fluxo de Configuração e Reserva

```mermaid
flowchart LR
    subgraph P["Proprietário (Configuração única)"]
        P1["Configura intervalo e antecedência em empresa"] --> P2["Define funcionamento semanal e exceções"]
        P2 --> P3["Cadastra jornadas e intervalos dos profissionais"]
        P3 --> P4["Vincula serviços aos profissionais"]
    end

    subgraph C["Cliente (Agendamento Online)"]
        C1["Escolhe profissional e serviço(s)"] --> C2["Escolhe data"]
        C2 --> C3["Backend calcula disponibilidade"]
        C3 --> C4["Seleciona horário"]
        C4 --> C5["Backend valida e grava reserva"]
    end
```

### Prevenção de Concorrência na Reserva

```mermaid
sequenceDiagram
    participant C as Cliente / Frontend
    participant API as AgendamentoService
    participant DB as PostgreSQL (agendamentos)

    C->>API: Solicita reserva (profissional, serviço, início)
    API->>DB: BEGIN TRANSACTION
    API->>DB: Revalida disponibilidade (regras + exceções + ativos)
    alt Horário indisponível na validação prévia
        API-->>C: 409 Conflict (horário ocupado + sugestões)
    else Horário aparentemente livre
        API->>DB: INSERT INTO agendamentos (...)
        alt Violação de ex_agendamentos_sem_sobreposicao
            DB-->>API: Erro GiST (conflito simultâneo)
            API->>DB: ROLLBACK
            API-->>C: 409 Conflict (horário acabou de ser ocupado)
        else Sucesso
            API->>DB: INSERT INTO agendamento_historico (...)
            API->>DB: COMMIT
            API-->>C: 201 Created (agendamento confirmado)
        end
    end
```

---

## 15. Índices Recomendados

```sql
CREATE INDEX ix_est_hor_empresa_dia
    ON estabelecimento_horarios (empresa_id, dia_semana);

CREATE INDEX ix_est_exc_empresa_data
    ON estabelecimento_excecoes (empresa_id, data);

CREATE INDEX ix_agenda_regras_profissional_dia
    ON agenda_regras (empresa_id, profissional_id, dia_semana);

CREATE INDEX ix_agenda_intervalos_regra
    ON agenda_intervalos (regra_id);

CREATE INDEX ix_agenda_excecoes_profissional_data
    ON agenda_excecoes (empresa_id, profissional_id, data);

CREATE INDEX ix_agendamentos_cliente
    ON agendamentos (empresa_id, cliente_id);
```

> O índice de agendamentos por profissional e período já é atendido pelo índice GiST criado pela restrição `ex_agendamentos_sem_sobreposicao`.

---

## 16. Responsabilidades no Backend (.NET)

As regras de negócio ficam encapsuladas nos serviços do módulo `Agendamentos`:

| Serviço | Responsabilidade |
| --- | --- |
| `AgendaService` | Gerenciar regras (`agenda_regras`), intervalos (`agenda_intervalos`) e vínculos (`profissional_servicos`) |
| `DisponibilidadeService` | Calcular horários disponíveis e validar antecedência |
| `AgendamentoService` | Criar, confirmar, cancelar, concluir e consultar agendamentos |
| `ExcecaoAgendaService` | Gerenciar bloqueios e disponibilidades extras (empresa e profissional) |
| `HistoricoAgendamentoService` | Registrar e consultar `agendamento_historico` |

---

## 17. Ordem de Implementação Sugerida

1. Adicionar configurações de agenda na tabela `empresa`.
2. Criar `estabelecimento_horarios` e `estabelecimento_excecoes`.
3. Criar `agenda_regras`, `agenda_intervalos` e `agenda_excecoes`.
4. Criar `profissional_servicos`.
5. Criar `agendamentos` (com extensão `btree_gist` e restrição `ex_agendamentos_sem_sobreposicao`) e `agendamento_historico`.
6. Implementar `DisponibilidadeService` (cálculo de horários livres).
7. Implementar `AgendamentoService` (criação transacional, validação de concorrência, histórico e expiração de `PENDENTE`).
8. Integrar com as telas do painel administrativo e com o fluxo público (`/b/[slug]`).
