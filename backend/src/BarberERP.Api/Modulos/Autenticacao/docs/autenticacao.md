# Módulo de Autenticação — Guia Completo

## 1. Objetivo e Escopo

Responsável por autenticar usuários no Barber ERP, gerenciar sessões via cookie `HttpOnly`, controlar a seleção de barbearia ativa quando o usuário possui vínculo com mais de uma empresa, aplicar proteções contra força bruta e registrar o rastro de segurança (`tentativa_login` e `evento_seguranca`).

---

## 2. Como funciona o Login (Visão Visual)

```mermaid
sequenceDiagram
    participant U as Usuário (Frontend)
    participant API as AutenticacaoController
    participant Svc as AutenticacaoService
    participant DB as PostgreSQL

    U->>API: POST /api/autenticacao/login (email, senha, empresaId?)
    API->>Svc: EntrarAsync(...)
    Svc->>DB: 1. Verifica limite por IP (10/min) e falhas por e-mail (5 em 15min)
    Svc->>DB: 2. Valida usuário e senha (PasswordHasher)
    alt Credenciais inválidas
        Svc->>DB: Registra falha em tentativa_login
        Svc-->>U: 400/401 com mensagem única ("E-mail ou senha inválidos")
    else Usuário tem 2 ou mais barbearias e não informou empresaId
        Svc-->>U: 200 OK { requerSelecaoEmpresa: true, empresasDisponiveis: [...] }
        Note over U,API: O usuário escolhe a barbearia e envia o login novamente com empresaId
    else Login válido com barbearia definida
        Svc->>Svc: Gera token aleatório (256 bits) e calcula hash SHA-256
        Svc->>DB: Salva sessão (apenas hash_token) e evento LoginSucesso
        API-->>U: 200 OK + Set-Cookie: barber_sessao (HttpOnly, SameSite=Lax)
    end
```

### Por que guardamos apenas o hash SHA-256 do token?
Se algum dia o banco de dados vazar, ninguém conseguirá usar os hashes da tabela `sessao` para se passar pelos usuários, porque o cookie no navegador guarda o **token original** e o banco guarda apenas uma **impressão digital irreversível (SHA-256)** dele.

### Como funciona a proteção CSRF?
Mesmo usando cookie `HttpOnly` com `SameSite=Lax`, toda requisição que altera dados (`POST`, `PUT`, `PATCH`, `DELETE`) em `/api` exige o cabeçalho:
```http
X-Requested-With: BarberERP
```
Um site malicioso terceiro não consegue enviar cabeçalhos customizados por formulários HTML comuns, bloqueando ataques CSRF.

---

## 3. Regras de Negócio

- **Cookie da sessão:** nome `barber_sessao`, `HttpOnly = true`, `SameSite = Lax`, `Secure = true` fora de desenvolvimento.
- **Expiração da sessão:** duração máxima de **14 dias** e expiração após **7 dias** sem uso (configurável).
- **Empresa ativa fixa na sessão:** o usuário pode pertencer a várias barbearias (`usuario_empresa`), mas cada sessão fixa uma `empresa_id` e um papel (`Proprietario` ou `Barbeiro`).
- **Bloqueio e limite de tentativas:**
  - Bloqueio temporário após **5 falhas em 15 minutos** para o mesmo e-mail.
  - Limite de **10 tentativas por minuto por IP**.
  - A mensagem de erro é sempre a mesma para e-mail inexistente, senha errada ou usuário inativo.
- **Política de senha:** hash via `PasswordHasher` do ASP.NET Core; mínimo de **8 caracteres**, contendo letras e números.
- **Troca de senha:** ao trocar a senha, todas as outras sessões ativas do usuário são revogadas automaticamente.

---

## 4. Modelo de Dados

```mermaid
erDiagram
    sessao {
        bigint id PK
        bigint usuario_id FK
        bigint empresa_id FK
        varchar papel
        varchar hash_token UK
        varchar endereco_ip
        varchar agente_usuario
        timestamptz criado_em
        timestamptz ultimo_acesso_em
        timestamptz expira_em
        timestamptz revogada_em
    }

    tentativa_login {
        bigint id PK
        varchar hash_email
        varchar endereco_ip
        boolean sucesso
        varchar motivo_falha
        timestamptz tentado_em
    }

    evento_seguranca {
        bigint id PK
        bigint usuario_id
        bigint empresa_id
        varchar tipo_evento
        varchar detalhes
        varchar endereco_ip
        timestamptz criado_em
    }
```

### Detalhamento das Tabelas

#### Tabela `sessao`
| Coluna | Tipo | Restrições / Índices | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | PK | Identificador da sessão |
| `usuario_id` | `bigint` | NOT NULL, FK → `usuario.id` | Usuário dono da sessão |
| `empresa_id` | `bigint` | NOT NULL, FK → `empresa.id` | Barbearia ativa nesta sessão |
| `papel` | `varchar(30)` | NOT NULL | Papel do usuário na empresa ativa (`Proprietario`, `Barbeiro`) |
| `hash_token` | `varchar(64)` | NOT NULL, UNIQUE | Hash SHA-256 do token do cookie |
| `endereco_ip` | `varchar(45)` | NULL | IP de origem da sessão |
| `agente_usuario` | `varchar(500)` | NULL | User-Agent do navegador/dispositivo |
| `criado_em` | `timestamptz` | NOT NULL | Data/hora de criação (UTC) |
| `ultimo_acesso_em` | `timestamptz` | NOT NULL | Última atividade registrada (UTC) |
| `expira_em` | `timestamptz` | NOT NULL | Data/hora limite absoluta (UTC) |
| `revogada_em` | `timestamptz` | NULL | Data/hora em que foi encerrada/revogada (UTC) |

#### Tabela `tentativa_login`
| Coluna | Tipo | Restrições / Índices | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | PK | Identificador do registro |
| `hash_email` | `varchar(64)` | NOT NULL, INDEX | Hash SHA-256 do e-mail normalizado |
| `endereco_ip` | `varchar(45)` | NOT NULL, INDEX | IP da requisição |
| `sucesso` | `boolean` | NOT NULL | Indica se a tentativa teve êxito |
| `motivo_falha` | `varchar(100)` | NULL | Motivo técnico interno (nunca exposto ao cliente) |
| `tentado_em` | `timestamptz` | NOT NULL, INDEX | Data/hora da tentativa (UTC) |

#### Tabela `evento_seguranca`
| Coluna | Tipo | Restrições / Índices | Descrição |
| --- | --- | --- | --- |
| `id` | `bigint` | PK | Identificador do evento |
| `usuario_id` | `bigint` | NULL, INDEX | Usuário relacionado ao evento |
| `empresa_id` | `bigint` | NULL | Empresa ativa no momento do evento |
| `tipo_evento` | `varchar(50)` | NOT NULL | Ex.: `LoginSucesso`, `Logout`, `SessaoRevogada`, `SenhaTrocada` |
| `detalhes` | `varchar(500)` | NULL | Descrição resumida sem dados sensíveis |
| `endereco_ip` | `varchar(45)` | NULL | IP de origem |
| `criado_em` | `timestamptz` | NOT NULL | Data/hora do evento (UTC) |

---

## 5. Endpoints (`/api/autenticacao`)

| Método | Rota | Permissão | Descrição |
| --- | --- | --- | --- |
| `POST` | `/api/autenticacao/login` | Anônimo | Autentica por e-mail/senha (e `EmpresaId` opcional) e grava cookie |
| `POST` | `/api/autenticacao/logout` | Autenticado | Encerra a sessão atual e remove o cookie |
| `GET` | `/api/autenticacao/eu` | Autenticado | Retorna dados do usuário logado, empresa ativa e papel |
| `POST` | `/api/autenticacao/trocar-senha` | Autenticado | Altera a senha do usuário e revoga as outras sessões |
| `GET` | `/api/autenticacao/sessoes` | Autenticado | Lista as sessões ativas do usuário ("Minha conta") |
| `DELETE` | `/api/autenticacao/sessoes/{sessaoId}` | Autenticado | Revoga uma sessão específica do usuário |
| `POST` | `/api/autenticacao/logout-todas` | Autenticado | Encerra todas as sessões do usuário |

---

## 6. DTOs

- `RequisicaoLoginDto`: `Email`, `Senha`, `EmpresaId` (opcional).
- `RespostaLoginDto`: `LoginConcluido`, `RequerSelecaoEmpresa`, `EmpresasDisponiveis`, `Usuario`.
- `EmpresaDisponivelLoginDto`: `EmpresaId`, `NomeEmpresa`, `Papel`.
- `UsuarioAutenticadoDto`: `UsuarioId`, `NomeUsuario`, `Email`, `EmpresaId`, `NomeEmpresa`, `Papel`.
- `TrocarSenhaDto`: `SenhaAtual`, `NovaSenha`, `ConfirmacaoNovaSenha`.
- `SessaoAtivaDto`: `SessaoId`, `EnderecoIp`, `AgenteUsuario`, `CriadoEm`, `UltimoAcessoEm`, `ExpiraEm`, `SessaoAtual`.

---

## 7. Decisões e Pendências

- **Decisão:** estrutura inicial criada apenas com classes, interfaces, DTOs e comentários explicativos antes da implementação da lógica.
- **Pendência:** integrar com os módulos `Usuarios` e `Empresas` via interfaces de `Service` assim que forem modelados.
- **Pendência:** implementar rate limiting na página pública `/b/{slug}`.

## 8. Documentação Detalhada
- [Documentação do Service (Fluxo e Métodos)](service.md)
- [Documentação das Configurações (EF Core e OpcoesAutenticacao)](configuracoes.md)
