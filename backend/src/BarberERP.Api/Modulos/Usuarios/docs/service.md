# Service — Módulo de Usuários e Permissões

Documentação detalhada dos serviços [UsuarioService.cs](../Services/UsuarioService.cs), [PermissaoService.cs](../Services/PermissaoService.cs) e [ProvedorIdentidadeAutenticacao.cs](../Services/ProvedorIdentidadeAutenticacao.cs).

---

## 1. Fluxo de Cadastro de Usuário (`UsuarioService.CriarAsync`)

```mermaid
flowchart TD
    Inicio["Recebe CriarUsuarioBarbeariaDto"] --> Perm{"Usuário atual tem usuarios.gerenciar?"}
    Perm -- "Não" --> Erro403["403 - Sem permissão"]
    Perm -- "Sim" --> ValidaDados{"Nome e Email válidos?"}
    ValidaDados -- "Não" --> Erro400["400 - Dados obrigatórios"]
    ValidaDados -- "Sim" --> BuscaGrupo{"GrupoId pertence à barbearia ativa?"}
    BuscaGrupo -- "Não" --> Erro404["404 - Grupo não encontrado"]
    BuscaGrupo -- "Sim" --> BuscaEmail{"E-mail já existe em usuario?"}
    BuscaEmail -- "Não" --> ValidaSenha["Valida senha provisória (mín. 8 chars, letras+números)"]
    ValidaSenha --> CriaUsuario["Cria Usuario (ExigeTrocaSenha = true, Hash)"]
    BuscaEmail -- "Sim" --> JaVinculado{"Já vinculado a esta barbearia?"}
    JaVinculado -- "Sim" --> Erro409["409 - E-mail já cadastrado na barbearia"]
    JaVinculado -- "Não" --> CriaVinculo
    CriaUsuario --> CriaVinculo["Cria UsuarioEmpresa (GrupoId + Papel = Nome do Grupo)"]
    CriaVinculo --> Fim["Retorna UsuarioBarbeariaDto com permissões do grupo"]
```

---

## 2. Fluxo de Verificação de Permissão (`PermissaoService.UsuarioAtualTemPermissaoAsync`)

```mermaid
flowchart TD
    Inicio["Verifica codigoPermissao para o usuário logado"] --> EhProp{"Papel == Proprietario?"}
    EhProp -- "Sim" --> Libera["Retorna true"]
    EhProp -- "Não" --> BuscaVinculo["Busca vínculo ativo em usuario_empresa"]
    BuscaVinculo --> TemExcecao{"Existe exceção em usuario_permissoes?"}
    TemExcecao -- "Sim" --> UsaExcecao["Retorna Excecao.Permitido (true ou false)"]
    TemExcecao -- "Não" --> VerificaGrupo["Verifica se GrupoId contém a permissão em grupo_permissoes"]
```

---

## 3. Explicação dos Métodos

### `UsuarioService`
- **`ListarPaginadoAsync(FiltroPaginadoDto)`**: exige `usuarios.gerenciar`, normaliza paginação (1..100), filtra por `_usuarioLogado.EmpresaId` e busca por nome/e-mail.
- **`CriarAsync(CriarUsuarioBarbeariaDto)`**: garante que o grupo pertence à empresa ativa, cria o usuário com senha provisória (`ExigeTrocaSenha = true`) ou reaproveita usuário existente de outra unidade, e grava `UsuarioEmpresa` com `GrupoId`.
- **`AtualizarAsync(usuarioEmpresaId, AtualizarUsuarioBarbeariaDto)`**: atualiza nome, telefone, grupo (`GrupoId` / `Papel`) e status `Ativo` dentro da barbearia logada.

### `PermissaoService`
- **`ListarCatalogoAsync()`**: garante o seed das permissões padrão do sistema e retorna o catálogo completo.
- **`ListarGruposDaEmpresaAsync()`**: garante que a barbearia possui os grupos padrão (`Proprietario` e `Barbeiro`) e retorna cada grupo com os IDs de suas permissões.
- **`AtualizarPermissoesDoGrupoAsync(grupoId, dto)`**: exige `permissoes.gerenciar` e substitui as permissões do grupo na empresa ativa.
- **`ListarPermissoesDoUsuarioAsync(usuarioEmpresaId)`**: combina o catálogo, as permissões do grupo e as exceções individuais para exibir na tela.
- **`SalvarExcecoesDoUsuarioAsync(usuarioEmpresaId, dto)`**: grava apenas as permissões que possuem exceção explícita (`Permitido = true` ou `false`); itens com `null` voltam a seguir o grupo.

### `ProvedorIdentidadeAutenticacao`
- Ponte limpa usada pelo módulo `Autenticacao` para consultar `administradores_sistema` e `usuario` sem acoplar repositórios.
