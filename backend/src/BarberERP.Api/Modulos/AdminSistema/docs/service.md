# Service e Fluxo — Módulo AdminSistema (Master)

Documentação do fluxo de inicialização segura e administração global do SaaS (`Modulos/AdminSistema/`).

---

## 1. Fluxo de Criação Segura e Primeiro Acesso do Master

```mermaid
flowchart TD
    CLI["CLI: criar-admsistema --nome --email --senha"] --> Valida{"Senha >= 8 chars (letras+números) e e-mail único?"}
    Valida -- "Não" --> ErroCLI["Retorna código 1 com mensagem de erro"]
    Valida -- "Sim" --> Hash["Gera hash via PasswordHasher"]
    Hash --> Salva["Salva em administradores_sistema (ExigeTrocaSenha = true)"]
    Salva --> Login["Master faz login em /admin"]
    Login --> Troca{"ExigeTrocaSenha == true?"}
    Troca -- "Sim" --> DefineSenha["Define senha definitiva própria (2FA previsto)"]
    Troca -- "Não" --> PainelAdmin["Acessa painel exclusivo /admin (cria barbearias e proprietários)"]
```

---

## 2. Componentes Atuais

- **`ComandoCriarAdmSistema`** ([ComandoCriarAdmSistema.cs](../../../Compartilhado/Comandos/ComandoCriarAdmSistema.cs)): cria o primeiro Master diretamente em `administradores_sistema` via CLI.
- **`AdmSistemaRepository`** ([AdmSistemaRepository.cs](../Repositories/AdmSistemaRepository.cs)): consulta e atualiza registros em `administradores_sistema` (`ObterPorEmailAsync`, `ObterPorIdAsync`, `AtualizarAsync`).
- **Serviços futuros (`/admin`):** `AdminSistemaService` e `AdminSistemaController` para cadastrar barbearias, bloquear unidades por inadimplência e gerenciar planos.
