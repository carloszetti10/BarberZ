# 0001 — Padrão de Nomenclatura, Simplicidade e Clareza de Código

## Contexto / Problema

O projeto precisa evoluir rápido, ser fácil de manter e permitir que qualquer desenvolvedor entenda imediatamente a intenção de cada classe, método, parâmetro e variável, seguindo o estilo direto adotado no repositório de referência `SISTEMA_OS`.

## Decisão

1. **Identificadores em português (sem acentos):** nomes de classes, interfaces, métodos, propriedades, parâmetros e variáveis locais devem ser autoexplicativos e escritos em português sem acentos (ex.: `BuscarPorId`, `documentoSoDigitos`, `dataExpiracaoUtc`).
2. **Termos técnicos em inglês:** sufixos arquiteturais padrão seguem a convenção do framework e da arquitetura (`Controller`, `Service`, `Repository`, `Dto`, `Configuration`).
3. **Código simples e direto:** preferir `if` explícitos, variáveis bem nomeadas, fluxo linear sem aninhamentos profundos e sem abstrações desnecessárias.
4. **Comentários explicativos em português:** comentar o porquê da regra de negócio e o objetivo das classes/métodos de forma clara e objetiva.

## Motivo / Consequências

- Reduz o tempo de leitura e manutenção nos módulos.
- Evita código complexo ou críptico quando a lógica pode ser expressa de forma direta.
- Mantém alinhamento entre a documentação de negócio e o código-fonte.
