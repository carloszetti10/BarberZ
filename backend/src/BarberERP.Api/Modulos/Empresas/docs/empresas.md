# Módulo de Empresas (Barbearias)

## 1. Objetivo e Escopo

Representa as barbearias cadastradas na plataforma Barber ERP (`empresa`), incluindo nome, identificador público (`slug`), fuso horário, status (`ativa`), plano (`plano_id`) e vencimento (`data_vencimento`).

## 2. Fluxo de Criação pelo Painel Master (`/admin`)

1. O Administrador Master acessa o painel exclusivo (`/admin`).
2. Cadastra os dados da barbearia (`Nome`, `Slug`, `FusoHorario`).
3. Informa os dados do primeiro `Proprietario` (`Nome`, `Email`, `Telefone`) e define uma senha provisória (ou gera uma temporária).
4. O sistema cria a empresa, os grupos padrão (`Proprietario` e `Barbeiro`), o usuário proprietário com `exige_troca_senha = true` e o vínculo em `usuario_empresa`.
5. No primeiro acesso, o proprietário é obrigado a cadastrar sua senha definitiva.

## 3. Documentação Detalhada
- [Documentação do Service (Fluxo)](service.md)
- [Documentação das Configurações (EF Core)](configuracoes.md)
