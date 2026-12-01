# Configurações — Módulo de Autenticação

Documentação das configurações EF Core (`Configuracoes/`) e parâmetros de segurança (`OpcoesAutenticacao`) do módulo.

---

## 1. Mapeamentos EF Core (PostgreSQL — `snake_case`)

### `SessaoConfiguration` → tabela `sessao`
- **Chave primária:** `id` (`bigint`)
- **Colunas principais:**
  - `usuario_id` (`bigint`, nullable — preenchido para `Proprietario` e `Barbeiro`)
  - `administrador_sistema_id` (`bigint`, nullable — preenchido apenas para `AdmSistema`)
  - `empresa_id` (`bigint`, nullable — fixado na barbearia ativa; nulo para `AdmSistema`)
  - `papel` (`varchar(30)`, NOT NULL)
  - `hash_token` (`varchar(64)`, NOT NULL — hash SHA-256 do token do cookie)
  - `criado_em`, `ultimo_acesso_em`, `expira_em`, `revogada_em` (`timestamptz`)
- **Índices:**
  - `ux_sessao_hash_token` (Único em `hash_token` — garante busca rápida na validação do cookie)
  - `ix_sessao_usuario_id` (em `usuario_id` — acelera listagem de sessões ativas)

### `TentativaLoginConfiguration` → tabela `tentativa_login`
- **Colunas:** `id`, `hash_email` (`varchar(64)`), `endereco_ip` (`varchar(45)`), `sucesso` (`boolean`), `motivo_falha` (`varchar(100)`), `tentado_em` (`timestamptz`).
- **Índices:**
  - `ix_tentativa_login_hash_email_tentado_em` — usado para contar falhas seguidas por e-mail na janela de 15 minutos.
  - `ix_tentativa_login_endereco_ip_tentado_em` — usado para contar tentativas por IP na janela de 1 minuto.

### `EventoSegurancaConfiguration` → tabela `evento_seguranca`
- **Colunas:** `id`, `usuario_id`, `empresa_id`, `tipo_evento` (`varchar(50)`), `detalhes` (`varchar(500)`), `endereco_ip` (`varchar(45)`), `criado_em`.
- **Índice:** `ix_evento_seguranca_usuario_id_criado_em`.

---

## 2. Opções em `appsettings.json` (`OpcoesAutenticacao`)

| Chave (`Autenticacao:*`) | Padrão | Descrição |
| --- | --- | --- |
| `SessaoDuracaoMaximaDias` | `14` | Validade máxima quando "Manter conectado" está marcado |
| `SessaoInatividadeDias` | `7` | Tempo máximo sem atividade antes da sessão expirar |
| `LimiteFalhasPorEmail` | `5` | Falhas seguidas antes do bloqueio temporário por e-mail |
| `JanelaFalhasEmailMinutos` | `15` | Janela de tempo das falhas por e-mail |
| `LimiteTentativasPorIpPorMinuto` | `10` | Limite de tentativas por minuto por IP |
