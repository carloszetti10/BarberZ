# Agendamento Online — Fluxo do Cliente Final (`/b/[slug]`)

Documentação da interface front-end do módulo de agendamento público para o cliente final (etapa de front-end com dados simulados, antes da integração com o módulo de lançamento de horários do estabelecimento no backend).

## 1. Rota e Estrutura

- **Rota pública:** `frontend/src/app/b/[slug]/page.tsx` (ex.: `/b/empresa-exemplo`)
- **Módulo:** `frontend/src/modules/agendamento-publico/`
  - `types/agendamentoPublico.ts`: contratos de dados (`EstabelecimentoPublico`, `ClientePublico`, `ColaboradorPublico`, `ServicoPublico`, `DiaAgenda`, `HorarioDisponivel`, `AgendamentoConfirmado`, `ModoAcessoCliente`).
  - `utils/formatters.ts`: máscara de celular `(11) 99999-9999`, validação de número verdadeiro (`validarCelularVerdadeiro`), formatação de moeda/duração/data e geração de agenda de 14 dias (`gerarProximos14Dias`).
  - `services/agendamentoPublicoService.ts`: serviço mockado preparado para simular latência (skeletons), acesso/auto-cadastro, erro de conexão e conflito de horário ocupado.
  - `components/`:
    - `CabecalhoPublico.tsx`: cabeçalho fixo com logo/nome do estabelecimento, endereço resumido, botão WhatsApp e atalho para **Meu cadastro**.
    - `BarraProgressoEtapa.tsx`: indicador `"Etapa X de 4"`, barra de progresso e botão **Voltar**.
    - `TelaAcessoCliente.tsx`: entrada por celular + senha.
    - `TelaPerfilCliente.tsx`: tela para o cliente ajustar seu cadastro (nome e e-mail).
    - `EtapaColaboradores.tsx`: Etapa 1 — escolha obrigatória de um colaborador (sem opção "Sem preferência").
    - `EtapaServicos.tsx`: Etapa 2 — escolha de um ou mais serviços com resumo flutuante no rodapé.
    - `EtapaDataHorario.tsx`: Etapa 3 — faixa horizontal de 14 dias e grade de horários agrupados em Manhã / Tarde / Noite.
    - `EtapaConfirmacao.tsx`: Etapa 4 — dados do cliente, resumo, política de cancelamento e tratamento de horário ocupado.
    - `TelaSucessoAgendamento.tsx`: confirmação com geração de arquivo `.ics` (calendário), rota no mapa, WhatsApp e link para cancelar/reagendar.

## 2. Regras de Negócio Implementadas no Front-end

1. **Acesso com celular + senha e parâmetro do estabelecimento:**
   - Validação de celular brasileiro verdadeiro (DDD válido, 10 ou 11 dígitos, rejeição de sequências repetidas).
   - **Modo `"auto_cadastro"` (parâmetro do estabelecimento):** se o número e a senha já existirem, entra direto para a Etapa 1; se o número ainda não existir, solicita **Confirmar senha** e realiza o cadastro inicial na hora.
   - **Modo `"somente_cadastrados"` (parâmetro do estabelecimento):** apenas clientes previamente cadastrados pelo estabelecimento conseguem entrar (sem auto-cadastro).
   - **Ajuste de cadastro:** após autenticar, o cliente pode acessar **Meu cadastro** no cabeçalho para completar/atualizar nome e e-mail.
2. **Fluxo sequencial:**
   - **Etapa 1 (Colaborador):** escolha obrigatória de um profissional (não possui opção "Sem preferência").
   - **Etapa 2 (Serviços):** seleção múltipla com cálculo automático de duração e valor total no rodapé fixo.
   - **Etapa 3 (Dia e Horário):** 14 dias a partir de hoje, horários disponíveis/selecionados/indisponíveis e sugestão automática do próximo dia com vaga quando o dia selecionado estiver lotado.
   - **Etapa 4 (Confirmação):** campos com validação inline, resumo completo, política de cancelamento e recuperação caso o horário tenha acabado de ser ocupado.
3. **Design System:**
   - Mobile-first (`360–430px`) e coluna centralizada (`max-w-[480px]`) no desktop, botões com altura mínima de `48px`, campos com fonte `>= 16px` (`text-base`) e uso exclusivo dos tokens definidos em `frontend/src/app/globals.css`.

## 3. Simulação de Estados (Front-end)

Na parte inferior da página `/b/[slug]`, há um painel recolhível **"Simulação de parâmetros e estados (Front-end)"** para testar sem backend:
- Alternar o parâmetro do estabelecimento entre **Auto-cadastro (número + senha)** e **Somente cadastrados**.
- **Simular erro de conexão** (exibe o estado de erro com botão **Tentar novamente**).
- **Simular horário ocupado ao confirmar** (exibe o alerta de conflito na Etapa 4 com sugestões clicáveis de outros horários).
- Usuário de teste pré-cadastrado: celular `(11) 98765-4321`, senha `123456`.
