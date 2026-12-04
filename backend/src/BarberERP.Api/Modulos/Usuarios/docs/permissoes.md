# Módulo de Permissões (Perfis e Permissões)

Controla **o que cada usuário pode fazer em cada barbearia**. Usa perfis por empresa (um usuário pode ter **mais de um perfil**), um catálogo global de permissões e exceções por usuário.

Decisão de origem: [0003 — Permissões por perfil com exceções por usuário](../../../../../../docs/decisoes/0003-permissoes-por-perfil-com-excecoes-por-usuario.md).

## 1. Visão geral (banco multiempresa)

O banco é único e atende várias barbearias. Por isso há **duas camadas** de usuário:

| Camada | Tabela | Pergunta que responde |
| --- | --- | --- |
| Usuário do sistema | `usuario` | **Quem é** a pessoa? (login, senha) — global, um por e-mail |
| Usuário da empresa | `usuario_empresa` | **De qual barbearia** ela é? (os perfis dela lá ficam em `usuario_perfil`) |

Uma pessoa pode ter vários vínculos (ex.: barbeiro na barbearia A e proprietário na B), cada um com seus perfis e suas exceções.

```mermaid
erDiagram
    EMPRESA ||--o{ USUARIO_EMPRESA : "tem"
    USUARIO ||--o{ USUARIO_EMPRESA : "participa de"
    EMPRESA ||--o{ PERFIL : "possui"
    USUARIO_EMPRESA ||--o{ USUARIO_PERFIL : "tem perfis"
    PERFIL ||--o{ USUARIO_PERFIL : "é atribuído em"
    PERFIL ||--o{ PERFIL_PERMISSAO : "concede"
    PERMISSAO ||--o{ PERFIL_PERMISSAO : "é concedida em"
    USUARIO_EMPRESA ||--o{ USUARIO_PERMISSAO : "tem exceções"
    PERMISSAO ||--o{ USUARIO_PERMISSAO : "é exceção em"
```

## 2. Tabelas

Convenções: `snake_case`, chaves `bigint` (identity), datas em UTC (`timestamptz`), toda tabela de dados da barbearia com `empresa_id`.

### 2.1 `usuario` — usuário do sistema (global)

| Coluna | Tipo | Regra |
| --- | --- | --- |
| `id` | `bigint` | Chave primária |
| `nome` | `varchar(200)` | Obrigatório |
| `email` | `varchar(200)` | Como foi digitado |
| `email_normalizado` | `varchar(200)` | Minúsculo, sem espaços; **único** (`ux_usuario_email_normalizado`) |
| `hash_senha` | `varchar(500)` | Hash do `PasswordHasher`; nunca a senha |
| `ativo` | `boolean` | Inativo não consegue entrar em nenhuma barbearia |
| `criado_em`, `atualizado_em` | `timestamptz` | UTC |

Sem `empresa_id`: é a identidade da pessoa, comum a todas as barbearias.

### 2.2 `usuario_empresa` — vínculo do usuário com a empresa

| Coluna | Tipo | Regra |
| --- | --- | --- |
| `id` | `bigint` | Chave primária |
| `empresa_id` | `bigint` | FK → `empresa` |
| `usuario_id` | `bigint` | FK → `usuario` |
| `ativo` | `boolean` | Vínculo inativo bloqueia o acesso a esta barbearia (as outras continuam) |
| `criado_em`, `criado_por`, `atualizado_em`, `atualizado_por` | | Campos padrão |

- **Único:** `(usuario_id, empresa_id)` — `ux_usuario_empresa_usuario_id_empresa_id`.
- **Único:** `(id, empresa_id)` — `ux_usuario_empresa_id_empresa_id` (base para as chaves compostas de `usuario_perfil` e `usuario_permissao`).
- Os perfis do vínculo ficam em `usuario_perfil` (seção 2.7). O vínculo precisa ter **ao menos um perfil ativo** (validado no Service).
- Índice: `ix_usuario_empresa_empresa_id`.
- Auditada (`IAuditavel`).

### 2.3 `perfil` — conjunto de permissões de uma empresa

| Coluna | Tipo | Regra |
| --- | --- | --- |
| `id` | `bigint` | Chave primária |
| `empresa_id` | `bigint` | FK → `empresa` |
| `nome` | `varchar(80)` | Obrigatório; **único por empresa** (`ux_perfil_empresa_id_nome`) |
| `descricao` | `varchar(200)` | Opcional |
| `codigo` | `varchar(30)` | Só nos perfis padrão: `PROPRIETARIO`, `BARBEIRO`; único por empresa quando preenchido |
| `sistema` | `boolean` | `true` nos perfis padrão: não podem ser excluídos |
| `ativo` | `boolean` | Perfil inativo não pode ser atribuído a novos vínculos |
| `criado_em`, `criado_por`, `atualizado_em`, `atualizado_por` | | Campos padrão |

- **Único:** `(id, empresa_id)` — `ux_perfil_id_empresa_id` (base das FKs compostas de `usuario_perfil` e `perfil_permissao`).
- Índice: `ix_perfil_empresa_id`.
- Auditada.

### 2.4 `permissao` — catálogo global de permissões

| Coluna | Tipo | Regra |
| --- | --- | --- |
| `id` | `bigint` | Chave primária |
| `codigo` | `varchar(100)` | **Único** (`ux_permissao_codigo`); padrão `modulo[.recurso].acao`, em minúsculas |
| `modulo` | `varchar(50)` | Agrupa na tela (ex.: `clientes`, `agenda`) |
| `descricao` | `varchar(200)` | Texto exibido na tela de permissões |
| `ativo` | `boolean` | Permissão removida do código fica inativa (não é apagada) |

Sem `empresa_id`: é igual para todas as barbearias. Os códigos nascem no código-fonte (`CatalogoPermissoes`) e são **sincronizados** com a tabela na inicialização (insere os que faltam, inativa os que saíram). A barbearia não cria nem edita permissões.

### 2.5 `perfil_permissao` — permissões que o perfil concede

| Coluna | Tipo | Regra |
| --- | --- | --- |
| `empresa_id` | `bigint` | Mesma empresa do perfil |
| `perfil_id` | `bigint` | FK composta `(perfil_id, empresa_id)` → `perfil (id, empresa_id)` |
| `permissao_id` | `bigint` | FK → `permissao` |
| `criado_em`, `criado_por` | | Campos padrão |

- **Chave primária:** `(perfil_id, permissao_id)`. A presença da linha significa "concede".
- Índices: `ix_perfil_permissao_empresa_id` e `ix_perfil_permissao_permissao_id`.
- Auditada (mudança de permissão de perfil é sensível).

### 2.6 `usuario_permissao` — exceções de permissão do usuário

| Coluna | Tipo | Regra |
| --- | --- | --- |
| `id` | `bigint` | Chave primária |
| `empresa_id` | `bigint` | Mesma empresa do vínculo |
| `usuario_empresa_id` | `bigint` | FK composta `(usuario_empresa_id, empresa_id)` → `usuario_empresa (id, empresa_id)` |
| `permissao_id` | `bigint` | FK → `permissao` |
| `concedida` | `boolean` | `true` = concede **além** do perfil; `false` = **nega** mesmo que o perfil conceda |
| `motivo` | `varchar(200)` | Opcional: por que a exceção existe |
| `criado_em`, `criado_por`, `atualizado_em`, `atualizado_por` | | Campos padrão |

- **Único:** `(usuario_empresa_id, permissao_id)` — uma exceção por permissão em cada vínculo.
- Índice: `ix_usuario_permissao_empresa_id`.
- A exceção pertence ao **vínculo**, não ao usuário: a exceção na barbearia A não vale na barbearia B.
- Auditada.

### 2.7 `usuario_perfil` — perfis do usuário na empresa

Um usuário pode ter **mais de um perfil** em cada barbearia (ex.: Barbeiro e Recepcionista). Esta tabela liga o vínculo aos seus perfis.

| Coluna | Tipo | Regra |
| --- | --- | --- |
| `empresa_id` | `bigint` | Mesma empresa do vínculo e do perfil |
| `usuario_empresa_id` | `bigint` | FK composta `(usuario_empresa_id, empresa_id)` → `usuario_empresa (id, empresa_id)` |
| `perfil_id` | `bigint` | FK composta `(perfil_id, empresa_id)` → `perfil (id, empresa_id)` |
| `criado_em`, `criado_por` | | Campos padrão |

- **Chave primária:** `(usuario_empresa_id, perfil_id)`: o mesmo perfil não se repete no mesmo vínculo.
- As duas chaves compostas garantem que vínculo e perfil são **da mesma empresa**: não dá para atribuir um perfil de outra barbearia.
- Índices: `ix_usuario_perfil_empresa_id` e `ix_usuario_perfil_perfil_id` (usado para contar usuários por perfil e impedir a exclusão de perfil em uso).
- Auditada.

## 3. Como a permissão é decidida

Para o usuário `U` na empresa `E` e a permissão `P`:

1. Se o usuário, o vínculo ou a empresa estiver **inativo** → **nega**.
2. Se **algum** perfil ativo do vínculo for o **Proprietário** → **permite** (acesso total; exceções são ignoradas).
3. Se existir exceção com `concedida = false` para `P` → **nega** (vence todos os perfis).
4. Se existir exceção com `concedida = true` para `P` → **permite**.
5. Se **algum** dos perfis ativos do vínculo concede `P` em `perfil_permissao` → **permite**. Com vários perfis, as permissões **se somam** (união).
6. Caso contrário → **nega** (negar por padrão).

| Perfis concedem? | Exceção | Resultado |
| --- | --- | --- |
| Nenhum perfil | nenhuma | Nega |
| Só um dos perfis | nenhuma | **Permite** (origem: perfil que concede) |
| Os dois perfis | nenhuma | Permite |
| Pelo menos um perfil | `concedida = false` | **Nega** (a exceção vence **todos** os perfis) |
| Nenhum perfil | `concedida = true` | **Permite** (origem: exceção concedida) |

Perfis **inativos** não contam. A consulta de permissões efetivas devolve, para cada permissão, o resultado, a **origem** (`Proprietario`, `Perfil`, `ExcecaoConcedida` ou `ExcecaoNegada`) e os **nomes dos perfis** que a concedem, para a tela de permissões mostrar de onde veio cada acesso.

## 4. Catálogo inicial de permissões (MVP)

Padrão do código: `modulo[.recurso].acao`.

| Módulo | Códigos |
| --- | --- |
| Empresa e configurações | `empresa.visualizar`, `empresa.editar`, `parametros.visualizar`, `parametros.editar` |
| Usuários e acesso | `usuarios.visualizar`, `usuarios.criar`, `usuarios.editar`, `usuarios.inativar`, `usuarios.permissoes.gerenciar`, `perfis.visualizar`, `perfis.gerenciar` |
| Clientes | `clientes.visualizar`, `clientes.criar`, `clientes.editar`, `clientes.excluir` |
| Serviços | `servicos.visualizar`, `servicos.criar`, `servicos.editar`, `servicos.excluir` |
| Profissionais | `profissionais.visualizar`, `profissionais.criar`, `profissionais.editar`, `profissionais.excluir` |
| Agenda | `agenda.visualizar_propria`, `agenda.visualizar_todas`, `agenda.agendamentos.criar`, `agenda.agendamentos.editar`, `agenda.agendamentos.cancelar`, `agenda.bloqueios.gerenciar` |
| Auditoria | `auditoria.visualizar` |
| Financeiro (pós-MVP) | `financeiro.visualizar`, `financeiro.registrar` |

### Perfis padrão (criados com cada empresa)

| Perfil | Permissões |
| --- | --- |
| **Proprietário** (`PROPRIETARIO`) | Todas, sempre. Fixo: não edita permissões, não recebe exceções, não é excluído. |
| **Barbeiro** (`BARBEIRO`) | `agenda.visualizar_propria`, `agenda.agendamentos.criar`, `agenda.agendamentos.editar`, `agenda.agendamentos.cancelar`, `clientes.visualizar`, `clientes.criar`, `clientes.editar`, `servicos.visualizar`, `profissionais.visualizar`. Editável pelo proprietário; não é excluído. |

## 5. Como o código verifica a permissão

- **Constantes** em `Compartilhado/Autorizacao/CatalogoPermissoes.cs` (uma por código), usadas no atributo e na sincronização.
- **Atributo** `[RequerPermissao(CatalogoPermissoes.ClientesVisualizar)]` nos Controllers. Por trás dele, uma política dinâmica e um *handler* que consulta o `IPermissaoService`.
- **Sem permissão:** HTTP 403. **Sem login:** HTTP 401 (já tratado pelo esquema de sessão).
- **Regras de escopo** ficam no Service. Exemplo: com `agenda.visualizar_propria` (sem `agenda.visualizar_todas`) o Service filtra os agendamentos do profissional ligado ao usuário (`profissional.usuario_id`).
- **Frontend:** o endpoint `GET /api/autenticacao/eu` devolve os perfis do usuário e a lista de permissões efetivas para mostrar ou esconder menus e botões. É apenas visual: **o backend sempre revalida**.

```csharp
[HttpGet]
[RequerPermissao(CatalogoPermissoes.ClientesVisualizar)]
public async Task<IActionResult> ListarAsync([FromQuery] FiltroClienteDto filtro) { ... }
```

### Cache

- Chave por `(empresa, versão da empresa, usuário)`, validade de 5 minutos.
- Mudou uma **exceção** ou os **perfis do usuário** → invalida o usuário. Mudou um **perfil ou suas permissões** → incrementa a versão da empresa (invalida todos os usuários dela). Mudou **vínculo, usuário ou empresa ativos/inativos** → invalida e revoga as sessões.
- Com mais de uma instância da API, usar validade curta (60 s) ou cache distribuído.

## 6. Regras de negócio e segurança

1. Toda empresa nova nasce com os perfis **Proprietário** e **Barbeiro**.
2. Todo vínculo precisa ter **ao menos um perfil ativo**; um usuário pode ter **vários** (as permissões se somam).
3. O perfil **Proprietário não se acumula** com outros perfis (o Service rejeita): ele já dá acesso total, e misturar só causa confusão.
4. Cada empresa precisa ter **ao menos um proprietário ativo**: não é possível inativar o último, nem remover dele o perfil Proprietário.
5. Perfil só é excluído se **nenhum vínculo** o usa (`usuario_perfil`); caso contrário, apenas inativado. Perfis padrão nunca são excluídos.
6. **Sem escalada de privilégio:** quem atribui perfis ou concede permissões só atribui perfis cujas permissões ele **já possui por inteiro**, e só concede o que ele mesmo possui. Também **não altera os próprios perfis nem as próprias exceções**.
7. Exceções **não se aplicam ao Proprietário**.
8. Perfil, permissão e vínculo de **outra empresa** respondem como "não encontrado" (404), nunca "proibido".
9. Mudanças em `usuario_empresa`, `usuario_perfil`, `perfil`, `perfil_permissao` e `usuario_permissao` são **auditadas** e geram evento de segurança.
10. A mudança de perfis ou de exceção vale na hora, sem exigir novo login (as permissões não ficam na sessão).
11. Desativar usuário, vínculo ou empresa **revoga as sessões** afetadas.

## 7. Endpoints planejados

| Método e rota | Permissão exigida |
| --- | --- |
| `GET /api/permissoes` (catálogo agrupado por módulo) | `perfis.visualizar` |
| `GET /api/perfis` (paginado) e `GET /api/perfis/{id}` | `perfis.visualizar` |
| `POST /api/perfis`, `PUT /api/perfis/{id}`, `DELETE /api/perfis/{id}` | `perfis.gerenciar` |
| `PUT /api/perfis/{id}/permissoes` (define as permissões do perfil) | `perfis.gerenciar` |
| `GET /api/usuarios/{id}/permissoes` (efetivas, com origem) | `usuarios.visualizar` |
| `PUT /api/usuarios/{id}/permissoes` (define as exceções) | `usuarios.permissoes.gerenciar` |
| `PUT /api/usuarios/{id}/perfis` (define os perfis do vínculo; lista com ao menos um) | `usuarios.editar` |

Endpoints de usuários (cadastro, listagem, inativação): ver [usuarios.md](../../Usuarios/docs/usuarios.md).

## 8. DTOs

| DTO | Uso | Campos principais |
| --- | --- | --- |
| `PermissaoDto` | Catálogo | `Codigo`, `Modulo`, `Descricao` |
| `CriarPerfilDto` | Inserir perfil | `Nome`, `Descricao` |
| `AtualizarPerfilDto` | Atualizar perfil | `Nome`, `Descricao`, `Ativo` |
| `PerfilDto` | Buscar perfil | `Id`, `Nome`, `Descricao`, `Sistema`, `Ativo`, `QuantidadeUsuarios`, `Permissoes` |
| `FiltroPerfilDto` | Busca paginada | `Pagina`, `TamanhoPagina`, `Busca`, `Ativo` |
| `DefinirPermissoesPerfilDto` | Definir permissões do perfil | `CodigosPermissoes` (lista) |
| `DefinirPerfisUsuarioDto` | Definir os perfis do usuário | `PerfilIds` (lista, ao menos um) |
| `ExcecaoPermissaoDto` | Uma exceção | `CodigoPermissao`, `Concedida`, `Motivo` |
| `DefinirExcecoesUsuarioDto` | Definir exceções do usuário | `Excecoes` (lista de `ExcecaoPermissaoDto`) |
| `PermissaoEfetivaDto` | Resultado da decisão | `Codigo`, `Modulo`, `Descricao`, `Concedida`, `Origem`, `Perfis` (nomes dos perfis que concedem) |

Resposta paginada padrão: `ResultadoPaginadoDto<T>` (ver arquitetura).

## 9. Estrutura do módulo

```
Modulos/Permissoes/
├── Controllers/     PerfisController.cs, PermissoesController.cs
├── Services/        IPerfilService, PerfilService, IPermissaoService, PermissaoService
├── Repositories/    IPerfilRepository, PerfilRepository, IPermissaoRepository, PermissaoRepository
├── Models/          Perfil, Permissao, PerfilPermissao, UsuarioPermissao
├── Dtos/
├── Configuracoes/   uma configuração por tabela
└── docs/            permissoes.md

Compartilhado/Autorizacao/
├── CatalogoPermissoes.cs        (constantes dos códigos)
├── RequerPermissaoAttribute.cs
├── PermissaoRequirement.cs e PermissaoAuthorizationHandler.cs
└── ProvedorPoliticasPermissao.cs
```

## 10. Testes obrigatórios

- Perfil, vínculo e exceção de uma empresa **não aparecem** para outra (isolamento).
- Não é possível criar vínculo com perfil de outra empresa (FK composta).
- **Negação vence:** perfil concede, exceção nega → nega.
- Exceção concedida libera o que o perfil não dá.
- Proprietário ignora exceções e tem todas as permissões.
- Não é possível conceder o que não possui nem alterar o próprio perfil.
- Não é possível inativar o último proprietário.
- Mudança de perfil vale na próxima requisição (cache invalidado).
- Mesmo usuário com perfis e exceções diferentes em duas empresas.
- Usuário com **dois perfis** recebe a **união** das permissões.
- Exceção negada vence mesmo quando **um ou mais** perfis concedem.
- Perfil inativo não conta; vínculo sem nenhum perfil ativo é rejeitado.
- Não é possível acumular Proprietário com outro perfil.
- Não é possível atribuir um perfil com permissões que o próprio usuário não possui.
- Não é possível excluir um perfil que ainda está em uso em `usuario_perfil`.

## 11. Impacto no que já existe

1. **`usuario_empresa`:** a coluna `papel` e a restrição `ck_usuario_empresa_papel` saem. **Não** entra `perfil_id`: os perfis ficam na nova tabela `usuario_perfil`. Se a migration `Inicial` ainda não foi aplicada, basta regenerá-la; se já foi, criar uma nova migration.
2. **Modelo `UsuarioEmpresa`:** `Papel` (texto) é removido. Novos modelos: `Perfil`, `Permissao`, `PerfilPermissao`, `UsuarioPerfil` e `UsuarioPermissao`.
3. **Sessão:** como o usuário pode ter vários perfis, `sessao.papel` e a claim `barber:papel` **deixam de existir**, e `IUsuarioLogado.Papel` também. "É proprietário?" e as permissões passam a vir do `IPermissaoService`. Os testes que usam `Papel` (UsuarioLogado, AutenticacaoService e middleware de sessão) precisam ser ajustados.
4. **Login:** `VinculoBarbeariaDto.Papel` e `EmpresaDisponivelLoginDto.Papel` viram `Perfis` (lista de nomes, só para exibição na escolha da barbearia).
5. **`ConstantesAutenticacao.Papeis`:** substituída pelos códigos dos perfis padrão (`PROPRIETARIO`, `BARBEIRO`).
6. **Comando `criar-proprietario`:** passa a sincronizar o catálogo, criar os perfis padrão da empresa e ligar o vínculo ao perfil Proprietário em `usuario_perfil`.
7. **`GET /api/autenticacao/eu`:** passa a devolver os perfis e as permissões efetivas.
8. **Controllers:** recebem `[RequerPermissao(...)]` conforme o catálogo.

## 12. Pontos em aberto

- **Vínculo de e-mail já existente:** ao cadastrar um usuário cujo e-mail já existe em outra barbearia, o MVP cria só o vínculo. O ideal (pós-MVP) é um **convite com aceite**, para ninguém ser vinculado sem saber e para não revelar quais e-mails existem.
- **Exceção com validade:** permitir data de expiração na exceção (ex.: cobertura de férias).
- **Perfis customizados no MVP:** liberar a criação de perfis novos já na primeira versão ou manter só os dois padrão (editáveis).
- **Escopo por unidade:** se um dia a barbearia tiver filiais, o escopo do vínculo passa a incluir a unidade.
