# Módulo AdminSistema (Master do SaaS)

## 1. Objetivo e Escopo

Gerencia a conta exclusiva do **Administrador Master** da plataforma Barber ERP, responsável por cadastrar e ativar/bloquear barbearias, gerenciar planos, assinaturas, inadimplência e criar o primeiro acesso de cada `Proprietario`.

## 2. Segurança e Regras de Negócio

- **Tabela isolada:** `administradores_sistema` é independente de `usuarios` e `usuario_empresa`. Nenhuma tela das barbearias consegue criar ou promover um usuário a Master.
- **Criação segura:** o primeiro Master é criado via comando controlado (`criar-admsistema`), sem senha fixa nem senha diária automática no código.
- **Troca obrigatória no primeiro acesso:** `exige_troca_senha = true` força a definição de uma senha definitiva no primeiro login.
- **Painel exclusivo:** `/admin`, separado do painel das barbearias.
- **Evolução prevista:** autenticação em dois fatores (2FA) obrigatória para o Master e auditoria de todas as ações administrativas.

## 3. Documentação Detalhada
- [Documentação do Service e Fluxo CLI](service.md)
- [Documentação das Configurações (EF Core)](configuracoes.md)
