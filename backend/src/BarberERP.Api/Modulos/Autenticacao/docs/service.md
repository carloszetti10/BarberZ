# Service — Módulo de Autenticação (`AutenticacaoService`)

Documentação detalhada dos métodos, regras de segurança e fluxo de execução do [AutenticacaoService.cs](../Services/AutenticacaoService.cs).

---

## 1. Fluxo Principal do Login (`EntrarAsync`)

```mermaid
flowchart TD
    Inicio["Recebe RequisicaoLoginDto, IP e UserAgent"] --> ValidaCampos{"Email e Senha preenchidos?"}
    ValidaCampos -- "Não" --> Erro400["400 - E-mail e senha são obrigatórios"]
    ValidaCampos -- "Sim" --> LimiteIP{"IP >= 10 tentativas/min?"}
    LimiteIP -- "Sim" --> Erro429IP["429 - Muitas tentativas por IP"]
    LimiteIP -- "Não" --> LimiteEmail{"Email >= 5 falhas em 15min?"}
    LimiteEmail -- "Sim" --> Erro429Email["429 - Bloqueio temporário"]
    LimiteEmail -- "Não" --> BuscaUsuario["Busca em administradores_sistema ou usuario"]
    BuscaUsuario --> DummyHash["Executa PasswordHasher (mesmo se null, evita timing attack)"]
    DummyHash --> CredOk{"Usuário ativo e senha confere?"}
    CredOk -- "Não" --> RegFalha["Registra TentativaLogin(false) + EventoSeguranca"] --> Erro401["401 - E-mail ou senha inválidos"]
    CredOk -- "Sim" --> RegSucesso["Registra TentativaLogin(true)"]
    RegSucesso --> EhMaster{"É AdmSistema?"}
    EhMaster -- "Sim" --> CriaSessaoMaster["Cria sessão global (EmpresaId = null, Papel = AdmSistema)"]
    EhMaster -- "Não" --> ListaLojas["Lista barbearias ativas em usuario_empresa"]
    ListaLojas --> QtdLojas{"Quantas barbearias?"}
    QtdLojas -- "0" --> Erro403["403 - Sem barbearia ativa"]
    QtdLojas -- "> 1 e EmpresaId nulo" --> Selecao["Retorna RequerSelecaoEmpresa = true + lista"]
    QtdLojas -- "1 ou EmpresaId informado" --> CriaSessaoLoja["Gera token 256 bits, salva hash SHA-256 na sessao"]
    CriaSessaoMaster --> Fim["Retorna RespostaLoginDto + TokenBruto para Cookie HttpOnly"]
    CriaSessaoLoja --> Fim
```

---

## 2. Explicação dos Métodos

| Método | Responsabilidade | Fluxo / Regras |
| --- | --- | --- |
| `EntrarAsync` | Autentica Master, Proprietário ou Barbeiro | Verifica limite por IP (`10/min`) e por e-mail (`5 falhas/15min`), executa verificação em tempo constante, trata seleção de barbearia quando há mais de uma, define validade (`14 dias` se `ManterConectado`, senão `1 dia`) e salva apenas o hash SHA-256 do token. |
| `SairAsync` | Encerra a sessão atual | Lê `SessaoId` de `IUsuarioLogado`, preenche `RevogadaEm = UtcNow` e grava `Logout` em `evento_seguranca`. |
| `ObterUsuarioAtualAsync` | Retorna dados do usuário logado | Busca dados em `IProvedorIdentidadeAutenticacao` usando `UsuarioId`, `EmpresaId` (nulo para `AdmSistema`) e `Papel` de `IUsuarioLogado`. |
| `TrocarSenhaAsync` | Altera a senha do usuário | Confere `NovaSenha == ConfirmacaoNovaSenha`, exige mínimo 8 caracteres com letras e números, valida `SenhaAtual`, atualiza o hash e revoga todas as outras sessões (`sessaoIdParaManter`). |
| `ListarSessoesAtivasAsync` | Lista sessões abertas ("Minha conta") | Busca sessões não revogadas/expiradas, filtra por inatividade (`7 dias`) e marca `SessaoAtual = true` na sessão corrente. |
| `EncerrarSessaoAsync` | Revoga uma sessão específica | Garante que a sessão pertence ao `UsuarioId` logado (senão `404`), marca `RevogadaEm` e registra `SessaoRevogada`. |
| `EncerrarTodasSessoesAsync` | Encerra todas as sessões | Revoga todas as sessões do usuário logado e registra `LogoutTodasSessoes`. |
