# Configurações — Módulo AdminSistema (Master)

Documentação da configuração EF Core em [AdministradorSistemaConfiguration.cs](../Configuracoes/AdministradorSistemaConfiguration.cs).

---

## `AdministradorSistemaConfiguration` → tabela `administradores_sistema`

- **Chave primária:** `id` (`bigint`)
- **Colunas:**
  - `nome` (`varchar(150)`, NOT NULL)
  - `email` (`varchar(200)`, NOT NULL)
  - `hash_senha` (`varchar(500)`, NOT NULL)
  - `exige_troca_senha` (`boolean`, NOT NULL — força troca de senha no primeiro acesso)
  - `ativo` (`boolean`, NOT NULL)
  - `criado_em` (`timestamptz`, NOT NULL)
- **Índice único:** `ux_administradores_sistema_email` em `email`.
- **Isolamento:** tabela completamente separada de `usuario` e `usuario_empresa`, impedindo elevação de privilégio pelas telas comuns das barbearias.
