# Service — Módulo de Empresas (Barbearias)

Documentação do fluxo de serviço previsto para o módulo `Empresas`.

---

## 1. Fluxo de Criação de Barbearia pelo Painel Master

```mermaid
flowchart TD
    Master["AdmSistema autenticado em /admin"] --> Dados["Envia dados da Barbearia + primeiro Proprietário"]
    Dados --> ValidaSlug{"Slug único disponível?"}
    ValidaSlug -- "Não" --> Erro409["409 - Slug já em uso"]
    ValidaSlug -- "Sim" --> CriaEmp["Cria registro na tabela empresa"]
    CriaEmp --> CriaGrupos["Cria grupos padrão (Proprietario e Barbeiro)"]
    CriaGrupos --> CriaProp["Cria Usuario Proprietário (ExigeTrocaSenha = true, senha provisória)"]
    CriaProp --> Vincula["Cria UsuarioEmpresa ligando ao grupo Proprietario"]
    Vincula --> Fim["Retorna dados da barbearia criada"]
```

---

## 2. Estado Atual e Próximos Passos

- **Model e Configuration:** já modelados em [Empresa.cs](../Models/Empresa.cs) e [EmpresaConfiguration.cs](../Configuracoes/EmpresaConfiguration.cs), integrados ao `AppDbContext` e à autenticação.
- **Service / Controller:** serão implementados junto ao painel `/admin` do módulo `AdminSistema`.
