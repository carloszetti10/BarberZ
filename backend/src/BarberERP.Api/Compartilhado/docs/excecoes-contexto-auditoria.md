# Guia Didático: Exceções, Contexto e Auditoria

Este guia explica **como funcionam, por que existem e como usar** as três peças centrais da pasta `Compartilhado/`.

---

## 1. Exceções (`Compartilhado/Excecoes/`)

### Por que fazemos assim?
Sem um tratador global, todo `Controller` precisaria de `try/catch` repetido. Com o `TratadorGlobalExcecoes`, o **Service** apenas lança a exceção certa e o **Controller** fica limpo.

### Fluxo de uma requisição com erro

```mermaid
flowchart TD
    Req["1. Requisição chega no Controller"] --> Svc["2. Controller chama o Service"]
    Svc --> Ok{"Deu tudo certo?"}
    Ok -- "Sim" --> Resp200["Retorna 200 / 201 / 204"]
    Ok -- "Erro de negócio (AplicacaoExcecao)" --> Tratador["3. TratadorGlobalExcecoes captura"]
    Ok -- "Erro técnico (InfraestruturaExcecao ou Exception)" --> Tratador
    Tratador -->|"AplicacaoExcecao"| RespNegocio["Devolve 400, 404 ou 409 com a mensagem amigável"]
    Tratador -->|"Erro técnico / inesperado"| LogErro["Grava erro completo no Log com CorrelationId"]
    LogErro --> Resp500["Devolve 500 com mensagem genérica (sem vazar detalhes)"]
```

### Qual exceção usar?

| Situação no Service | Como escrever | Status HTTP devolvido |
| --- | --- | --- |
| Campo obrigatório ou regra inválida | `throw AplicacaoExcecao.DadoInvalido("O nome é obrigatório.");` | `400 Bad Request` |
| Registro não existe ou é de outra empresa | `throw AplicacaoExcecao.NaoEncontrado("Cliente não encontrado.");` | `404 Not Found` |
| Conflito (ex.: horário ocupado, e-mail duplicado) | `throw AplicacaoExcecao.Conflito("Horário já reservado.");` | `409 Conflict` |
| Falha técnica grave ou violação interna | `throw new InfraestruturaExcecao("Sessão sem EmpresaId.");` | `500 Internal Server Error` |

### Exemplo prático (Controller + Service)

```csharp
// NO SERVICE: você só valida e lança a exceção. Nada de HTTP aqui.
public async Task<ClienteDto> BuscarPorId(long id)
{
    var cliente = await _repository.BuscarPorId(id);

    if (cliente == null)
        throw AplicacaoExcecao.NaoEncontrado("Cliente não encontrado.");

    return ClienteMapper.ParaDto(cliente);
}

// NO CONTROLLER: zero try/catch! O TratadorGlobalExcecoes cuida do erro automaticamente.
[HttpGet("{id}")]
public async Task<IActionResult> BuscarPorId(long id)
{
    var cliente = await _clienteService.BuscarPorId(id);
    return Ok(cliente);
}
```

### Exemplo de resposta JSON (`ProblemDetails`)

Quando ocorre um conflito (`409`), a API responde exatamente assim:

```json
{
  "title": "Conflito de dados",
  "status": 409,
  "detail": "Horário já reservado.",
  "instance": "/api/agendamentos",
  "correlationId": "req-98f1c2"
}
```

> **Dica:** O `correlationId` na resposta permite achar a linha exata nos logs do servidor quando um usuário reportar um erro.

---

## 2. Contexto do Usuário Logado (`Compartilhado/Contexto/`)

### Por que fazemos assim?
Em um SaaS multiempresa, **nunca podemos confiar no `EmpresaId` enviado pelo navegador** (um usuário mal-intencionado poderia trocar o ID no JSON e acessar dados de outra barbearia).
Por isso, o `EmpresaId` e o `UsuarioId` vêm **exclusivamente** da sessão validada no servidor via `IUsuarioLogado`.

### Como os dados chegam até o seu Service

```mermaid
sequenceDiagram
    participant Nav as Navegador
    participant Auth as Cookie barber_sessao
    participant Http as HttpContext (Claims)
    participant Ctx as UsuarioLogado
    participant Svc as Seu Service / DbContext

    Nav->>Auth: Envia requisição com cookie HttpOnly
    Auth->>Http: Valida sessão no banco e preenche Claims
    Svc->>Ctx: Lê _usuarioLogado.EmpresaId e _usuarioLogado.UsuarioId
    Ctx->>Http: Busca as claims seguras da requisição atual
    Http-->>Ctx: Retorna EmpresaId = 7, UsuarioId = 42
    Ctx-->>Svc: Entrega EmpresaId = 7 (garantido pelo servidor)
```

### Como usar no código

```csharp
public class ServicoService
{
    private readonly IUsuarioLogado _usuarioLogado;

    public ServicoService(IUsuarioLogado usuarioLogado)
    {
        _usuarioLogado = usuarioLogado;
    }

    public void ExemploDeUso()
    {
        // Sempre vem da sessão autenticada, nunca de parâmetro da URL ou body:
        long empresaId = _usuarioLogado.EmpresaId;
        long usuarioId = _usuarioLogado.UsuarioId;
        string papel = _usuarioLogado.Papel; // "Proprietario" ou "Barbeiro"
    }
}
```

---

## 3. Auditoria Automática (`Compartilhado/Auditoria/`)

### Por que fazemos assim?
Se cada desenvolvedor precisasse lembrar de gravar auditoria manualmente em todo `Criar`, `Atualizar` e `Excluir`, alguém acabaria esquecendo.
Com o `AuditoriaInterceptor`, **basta marcar a entidade com `IAuditavel`** e o Entity Framework Core faz tudo sozinho durante o `SaveChangesAsync()`.

### Passo a passo do que acontece no banco

```mermaid
sequenceDiagram
    participant Svc as Service
    participant EF as AppDbContext
    participant Int as AuditoriaInterceptor
    participant DB as PostgreSQL

    Svc->>EF: Altera um Servico (IAuditavel) e chama SaveChangesAsync()
    EF->>Int: 1. SavingChangesAsync (antes de gravar)
    Int->>Int: Captura valores Antes e Depois e mascara senhas/tokens (***)
    EF->>DB: 2. Executa INSERT / UPDATE / DELETE do Servico
    DB-->>EF: Retorna ID gerado (ex.: id = 18)
    EF->>Int: 3. SavedChangesAsync (depois de gravar)
    Int->>DB: 4. Grava registro na tabela "auditoria" com entidade_id = "18"
```

### Como ativar em uma nova entidade

Basta adicionar `: IAuditavel` na classe do modelo:

```csharp
// Só de implementar IAuditavel, qualquer inclusão, alteração ou exclusão
// dessa entidade será gravada automaticamente na tabela "auditoria".
public class Servico : IAuditavel
{
    public long Id { get; set; }
    public long EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
}
```

### Exemplo visual do que é gravado na tabela `auditoria`

Suponha que o proprietário alterou o preço do serviço **"Barba"** de `30.00` para `35.00`:

| Coluna | Valor gravado |
| --- | --- |
| `empresa_id` | `15` |
| `usuario_id` | `3` |
| `entidade` | `"Servico"` |
| `entidade_id` | `"18"` |
| `acao` | `"Alteracao"` |
| `valores_antes` | `{"Preco": 30.00}` |
| `valores_depois` | `{"Preco": 35.00}` |
| `criado_em` | `2026-12-01T14:15:00Z` |
| `correlation_id` | `"req-98f1c2"` |

> **Segurança automática:** Se uma entidade auditada tiver qualquer campo cujo nome contenha `senha`, `hash`, `token`, `segredo`, `secret` ou `password`, o valor é substituído automaticamente por `"***"` antes de ir para o JSON.

---

## 4. Como rodar os testes desta camada

Os testes unitários ficam em `backend/tests/BarberERP.Tests/Compartilhado/`:
- `ExcecoesTests.cs` — testa `400 / 404 / 409`, `500` genérico e `correlationId`.
- `UsuarioLogadoTests.cs` — testa leitura das claims e bloqueio quando não autenticado.
- `AuditoriaInterceptorTests.cs` — testa inclusão, alteração, exclusão, mascaramento `***` e entidades sem `IAuditavel`.

Para executar:
```bash
dotnet test backend/tests/BarberERP.Tests/BarberERP.Tests.csproj
```
