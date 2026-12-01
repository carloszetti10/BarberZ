# 0003 — Separação do Administrador Master e Grupos de Permissões

## Contexto / Problema

O administrador geral do SaaS (`Administrador do Sistema / Master`) possui responsabilidades globais (gerenciar barbearias, planos, inadimplência, bloqueios e configurações da plataforma) que não devem se misturar com os usuários de uma barbearia (`Proprietário` e `Barbeiro`). Além disso, as barbearias precisam de flexibilidade nas permissões sem configurar cada funcionário do zero.

## Decisão

1. **Tabelas separadas:** `administradores_sistema` é independente de `usuarios` e `usuario_empresa`.
2. **Papéis das barbearias:** apenas `Proprietario` (dono que gerencia a barbearia) e `Barbeiro` (profissional da rotina de trabalho).
3. **Grupos de permissões + Exceções individuais:**
   - Grupos padrão por empresa (`Proprietário` e `Barbeiro`), personalizáveis pelo proprietário (`grupos_permissoes`, `permissoes`, `grupo_permissoes`).
   - Exceções individuais por vínculo (`usuario_permissoes` com `permitido = true/false`) que sobrescrevem a regra do grupo para um usuário específico.
4. **Criação segura do Master e das Barbearias:**
   - Primeiro `Administrador do Sistema` criado via comando controlado (`criar-admsistema`) com configuração fora do código, sem senha fixa ou senha diária automática.
   - No primeiro acesso, o Master define sua senha definitiva (`exige_troca_senha = true`), com acesso exclusivo em `/admin`, auditoria completa e 2FA previsto.
   - Ao cadastrar uma barbearia pelo painel Master, o administrador cria manualmente o primeiro `Proprietario` com senha provisória/temporária, que deverá ser trocada no primeiro acesso.

## Motivo / Consequências

- Isolamento forte entre administração do SaaS e operação das barbearias.
- Impede que interfaces comuns das barbearias criem ou elevem usuários a Master.
- Controle granular de permissões com baixa complexidade operacional.
