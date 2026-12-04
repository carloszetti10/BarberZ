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


- # 0003 — Permissões por Perfil, com Exceções por Usuário (Multiempresa)

## Contexto / Problema

O banco é compartilhado por várias barbearias. A mesma pessoa pode trabalhar em mais de uma barbearia, com funções diferentes em cada uma. Cada barbearia precisa controlar o que cada pessoa pode fazer (ver clientes, cancelar agendamentos, ver o financeiro...) sem que uma barbearia interfira na outra. Também é preciso abrir exceções pontuais para um usuário sem criar um perfil novo.

## Decisão

1. **Usuário é global** (`usuario`): um login e uma senha para todo o sistema.
2. **A empresa do usuário é definida pelo vínculo** (`usuario_empresa`): é ele que diz "este usuário pertence a esta barbearia". Mesmo usuário, vínculos diferentes, perfis diferentes em cada um.
3. **Perfil é por empresa** (`perfil`): cada barbearia tem seus perfis. Toda empresa nasce com os perfis padrão **Proprietário** (acesso total e fixo) e **Barbeiro**.
4. **Permissão é um catálogo global** (`permissao`): os códigos existem no código-fonte (`CatalogoPermissoes`) e são sincronizados com a tabela. A barbearia não cria permissões, apenas escolhe quais cada perfil recebe.
5. **Permissões do perfil** (`perfil_permissao`): o que cada perfil pode fazer.
6. **Um usuário pode ter vários perfis** na mesma empresa (`usuario_perfil`). As permissões dos perfis **se somam**.
7. **Exceções do usuário** (`usuario_permissao`): por vínculo (`usuario_empresa`), concedem uma permissão a mais ou negam uma que o perfil daria.
8. **Regra de decisão:** negar por padrão; a exceção individual vence **todos** os perfis; a negação vence a concessão no mesmo nível; o Proprietário (que não se acumula com outros perfis) tem acesso total e não recebe exceções.
9. **As permissões efetivas são calculadas a cada requisição** (com cache curto), nunca congeladas na sessão. A mudança de perfil ou de exceção vale na hora.

## Motivo / Consequências

- Isolamento total entre barbearias: perfis, vínculos e exceções sempre carregam `empresa_id`, com chaves estrangeiras compostas que impedem misturar dados de empresas diferentes.
- Segue a mesma lógica de decisão já usada no Nortesys (negar por padrão, exceção individual acima do grupo, negação vence), o que reduz o esforço de entendimento.
- Perfis customizados por barbearia são possíveis sem mudança de código; novas permissões entram apenas por código (deploy).
- A sessão passa a ser apenas "quem está logado e em qual barbearia"; o papel gravado na sessão deixa de autorizar qualquer coisa.
- Como o usuário pode ter vários perfis, a sessão não guarda "o papel": nem `sessao.papel` nem `IUsuarioLogado.Papel` existem; tudo vem das permissões efetivas.
- Custo: uma consulta (cacheada) de permissões por requisição e a necessidade de invalidar o cache quando perfis ou exceções mudam.

