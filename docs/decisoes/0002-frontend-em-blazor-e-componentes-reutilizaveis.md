# 0002 — Frontend em Blazor e Componentes Reutilizáveis

## Contexto / Problema

O projeto precisa de agilidade no desenvolvimento do painel administrativo, compartilhamento direto de modelos/DTOs com o backend em .NET 8 e padronização visual em modo escuro (paleta de barbearia) com diálogos de confirmação, aviso e erro consistentes em todas as telas.

## Decisão

1. **Frontend em Blazor WebAssembly (.NET 8 — Razor Components)** em `frontend/BarberERP.Web/`, permitindo que o navegador fale diretamente com a API (preservando cookie `HttpOnly`, cabeçalho CSRF e IP real do cliente).
2. **Biblioteca de Componentes Reutilizáveis (`Components/Compartilhados/`):**
   - Toda tela do sistema (Agenda, Clientes, Serviços, Profissionais, Configurações, Autenticação) deve **reutilizar** os mesmos componentes visuais em vez de duplicar HTML/CSS de modais, botões ou painéis.
   - Destaque principal: `DialogoMensagem.razor` (confirmação, aviso e erro) e `PainelMarcaBarbearia.razor`.
3. **Tema Modo Escuro de Barbearia:** preto carvão (`#1C1C1E`), dourado latão (`#C9A24D`), bordô (`#7A1F2B`), âmbar (`#D98E04`), verde (`#3F8F5B`) e creme (`#F6F1E9`).

## Motivo / Consequências

- Mantém todo o time trabalhando em C# / .NET 8 no backend e no frontend.
- Garante consistência visual absoluta nos diálogos de confirmação, aviso e erro em todo o ERP.
