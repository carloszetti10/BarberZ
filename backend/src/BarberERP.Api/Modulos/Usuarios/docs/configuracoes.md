# Configurações — Módulo de Usuários e Permissões

Documentação das configurações EF Core em `Modulos/Usuarios/Configuracoes/`.

---

## 1. `UsuarioConfiguration` → tabela `usuario`
- **Colunas:** `id`, `nome` (`varchar(150)`), `email` (`varchar(200)`), `telefone` (`varchar(30)`, nullable), `hash_senha` (`varchar(500)`), `exige_troca_senha` (`boolean`), `ativo` (`boolean`), `criado_em`.
- **Índice único:** `ux_usuario_email` em `email`.
- **Observação:** Administradores Master **não** ficam aqui (ficam em `administradores_sistema`).

## 2. `UsuarioEmpresaConfiguration` → tabela `usuario_empresa`
- **Colunas:** `id`, `usuario_id` (FK → `usuario`), `empresa_id` (FK → `empresa`), `grupo_id` (FK opcional → `grupos_permissoes`), `papel` (`varchar(30)`), `ativo` (`boolean`), `criado_em`.
- **Índice único:** `ux_usuario_empresa_usuario_id_empresa_id` (impede o mesmo usuário ser vinculado duas vezes à mesma barbearia).

## 3. `PermissoesConfiguration` → tabelas de permissões
- **`grupos_permissoes` (`GrupoPermissaoConfiguration`):**
  - `id`, `empresa_id`, `nome` (`varchar(80)`), `criado_em`.
  - Índice único `ux_grupos_permissoes_empresa_id_nome`.
  - Possui **Global Query Filter** no `AppDbContext` filtrando automaticamente por `EmpresaId` do usuário logado.
- **`permissoes` (`PermissaoConfiguration`):**
  - `id`, `codigo` (`varchar(100)`), `nome` (`varchar(150)`), `modulo` (`varchar(60)`).
  - Índice único `ux_permissoes_codigo`.
- **`grupo_permissoes` (`GrupoPermissaoItemConfiguration`):**
  - Chave composta (`grupo_id`, `permissao_id`).
- **`usuario_permissoes` (`UsuarioPermissaoConfiguration`):**
  - `id`, `usuario_empresa_id`, `permissao_id`, `permitido` (`boolean`).
  - Índice único `ux_usuario_permissoes_usuario_empresa_id_permissao_id` (uma exceção por permissão para cada vínculo).
