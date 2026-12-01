# Configurações — Módulo de Empresas

Documentação da configuração EF Core em [EmpresaConfiguration.cs](../Configuracoes/EmpresaConfiguration.cs).

---

## `EmpresaConfiguration` → tabela `empresa`

- **Chave primária:** `id` (`bigint`)
- **Colunas:**
  - `nome` (`varchar(150)`, NOT NULL) — nome de exibição da barbearia.
  - `slug` (`varchar(100)`, NOT NULL) — identificador público usado na URL `/b/{slug}`.
  - `fuso_horario` (`varchar(60)`, NOT NULL, padrão `"America/Sao_Paulo"`) — usado na conversão de datas UTC para a tela.
  - `ativa` (`boolean`, NOT NULL) — permite ao Administrador Master bloquear/ativar uma unidade.
  - `plano_id` (`bigint`, nullable) — referência futura ao plano contratado.
  - `data_vencimento` (`timestamptz`, nullable) — controle futuro de assinatura e inadimplência.
  - `criado_em` (`timestamptz`, NOT NULL).
- **Índice único:** `ux_empresa_slug` em `slug`.
