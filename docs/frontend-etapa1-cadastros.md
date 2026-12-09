# Documentação Frontend — Etapa 1 (Cadastros Base e Configurações da Empresa)

> Implementação **somente frontend** com persistência local (`localStorage`) para validação visual e testes de fluxo antes da integração com a API .NET.

---

## 1. Rotas criadas e como acessar

Com o frontend rodando (`npm run dev` dentro de `frontend/`):

| Tela | Rota | Item no menu lateral |
| --- | --- | --- |
| **Clientes** | `/clientes` | Clientes |
| **Profissionais** | `/profissionais` | Profissionais |
| **Serviços** | `/servicos` | Serviços e pacotes |
| **Configurações da Empresa** | `/configuracoes` | Configurações |

> Todas as 4 telas funcionam mesmo sem o backend estar rodando: caso não haja sessão autenticada, o `CadastroBaseShell` exibe o usuário de demonstração e indica **`Modo Front`** no cabeçalho.

---

## 2. Arquivos criados e alterados

### Módulo compartilhado (`frontend/src/modules/cadastros-base/`)
- [`types/cadastrosBase.ts`](../frontend/src/modules/cadastros-base/types/cadastrosBase.ts) — Interfaces simples (`Cliente`, `Profissional`, `Servico`, `ConfiguracaoEmpresa`).
- [`services/cadastrosStorage.ts`](../frontend/src/modules/cadastros-base/services/cadastrosStorage.ts) — Leitura e gravação no `localStorage` com dados iniciais de exemplo (`barberz_demo_clientes_v1`, `barberz_demo_profissionais_v1`, `barberz_demo_servicos_v1`, `barberz_demo_empresa_v1`).
- [`components/CadastroBaseShell.tsx`](../frontend/src/modules/cadastros-base/components/CadastroBaseShell.tsx) — Wrapper do `AppShell` com navegação entre as páginas e fallback de usuário demo.

### Páginas (`frontend/src/app/`)
- [`clientes/page.tsx`](../frontend/src/app/clientes/page.tsx) — Listagem, busca por nome/telefone, cadastro, edição, validação de telefone único e inativação/reativação.
- [`profissionais/page.tsx`](../frontend/src/app/profissionais/page.tsx) — Listagem, busca por nome, cadastro, edição, controle de visibilidade no agendamento online e inativação/reativação.
- [`servicos/page.tsx`](../frontend/src/app/servicos/page.tsx) — Listagem, busca, cadastro, edição com duração (`1–480` min) e valor (`>= 0`), validação de nome único entre ativos e inativação/reativação.
- [`configuracoes/page.tsx`](../frontend/src/app/configuracoes/page.tsx) — Formulário de dados da empresa, endereço, fuso horário IANA e parâmetros gerais da agenda (`15/20/30` min, antecedência máxima e mínima).

### Navegação atualizada
- [`Navigation.tsx`](../frontend/src/components/layout/Navigation.tsx) — Links de Clientes, Profissionais, Serviços e Configurações apontando para as novas rotas.
- [`page.tsx`](../frontend/src/app/page.tsx) — Redirecionamento ao clicar nos itens do menu lateral na tela inicial.

---

## 3. Regras implementadas no Frontend

1. **Sem exclusão física:** nenhum registro é apagado; todos usam `ativo = true/false` com botões **Inativar / Reativar**.
2. **Clientes:** normalização de telefone (somente dígitos), mínimo de 10 dígitos e bloqueio de telefone duplicado.
3. **Serviços:** duração entre `1` e `480` minutos, valor `>= 0` e bloqueio de nome repetido entre serviços ativos.
4. **Empresa:** validação de `slug` (`^[a-z0-9-]+$`), antecedência máxima (`1` a `365` dias) e antecedência mínima (`>= 0` minutos).
