# Módulo de Usuários e Permissões

## 1. Objetivo e Escopo

Gerenciar os usuários das barbearias (`Proprietario` e `Barbeiro`), seus vínculos com cada empresa (`usuario_empresa`), os grupos de permissões (`grupos_permissoes`) e as exceções individuais (`usuario_permissoes`).

> **Importante:** O Administrador Master do SaaS **não** fica nesta tabela; ele reside em `administradores_sistema` (`Modulos/AdminSistema/`).

## 2. Regras de Negócio

- **Tipos de usuário na barbearia:**
  - `Proprietario`: dono da barbearia; inicia com todas as permissões administrativas da unidade.
  - `Barbeiro`: profissional; inicia com permissões voltadas à sua rotina (lançar agendamentos, consultar própria agenda, histórico próprio e comissões próprias).
- **Personalização por grupo:** o proprietário pode alterar as permissões padrão do grupo `Barbeiro` (ex.: permitir cadastrar clientes ou ver a agenda geral) e futuramente criar novos grupos.
- **Exceções individuais:** `usuario_permissoes` permite liberar ou bloquear uma permissão específica para um único usuário sem alterar o grupo inteiro (`permitido = true` libera; `permitido = false` bloqueia).
- **Troca obrigatória no primeiro acesso:** usuários criados manualmente pelo Master com senha provisória têm `exige_troca_senha = true` e devem definir sua senha definitiva ao entrar.

## 3. Permissões Padrão Iniciais

| Funcionalidade | Proprietário | Barbeiro (Padrão) |
| --- | --- | --- |
| Gerenciar barbearia | Sim | Não |
| Cadastrar clientes | Sim | Conforme permissão |
| Cadastrar serviços | Sim | Não |
| Gerenciar profissionais | Sim | Não |
| Lançar agendamentos | Sim | Sim |
| Consultar agenda geral | Sim | Não |
| Consultar própria agenda | Sim | Sim |
| Consultar histórico próprio | Sim | Sim |
| Consultar comissões próprias | Sim | Sim |
| Gerenciar usuários | Sim | Não |
| Gerenciar permissões | Sim | Não |
| Consultar financeiro geral | Sim | Não |

## 4. Endpoints

### `/api/usuarios`
- `GET /api/usuarios`: lista paginada dos usuários da barbearia ativa (exige `usuarios.gerenciar`).
- `POST /api/usuarios`: cadastra usuário na barbearia selecionando `GrupoId` (já vincula às permissões do grupo e exige `usuarios.gerenciar`).
- `PUT /api/usuarios/{usuarioEmpresaId}`: atualiza nome, telefone, grupo e status ativo.

### `/api/permissoes`
- `GET /api/permissoes/catalogo`: lista todas as permissões do sistema.
- `GET /api/permissoes/grupos`: lista os grupos da barbearia ativa com suas permissões.
- `PUT /api/permissoes/grupos/{grupoId}`: atualiza as permissões padrão de um grupo (exige `permissoes.gerenciar`).
- `GET /api/permissoes/usuarios/{usuarioEmpresaId}`: lista permissões efetivas do usuário (grupo + exceção individual).
- `PUT /api/permissoes/usuarios/{usuarioEmpresaId}`: salva exceções individuais (`Permitido = true/false/null`).

## 5. Documentação Detalhada
- [Documentação dos Services (Fluxos e Métodos)](service.md)
- [Documentação das Configurações (EF Core)](configuracoes.md)
