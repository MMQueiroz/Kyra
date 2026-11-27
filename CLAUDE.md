# Kyra

Simulador de orçamento para serviços de entrega e reuso de marmitas (embalagens retornáveis).
Calcula, com dados reais de localização e consumo, o **custo real por marmita** do ciclo
base → marmitaria → cliente final → base e, a partir dele, o **preço a cobrar de cada marmitaria**.

Nesta fase o software é um **simulador**, não um sistema de operação diária.

## Documentos carregados em toda sessão

- Especificação do produto (modelo de dados, roteirização, motor de cálculo, regras de negócio, MVP):
  @docs/marmitas/especificacao-software-orcamento-marmitas-retornaveis.md
- Padrões de desenvolvimento obrigatórios (C#/.NET, Clean Architecture, CQRS, testes, Git):
  @docs/padroes/CLAUDE-CLEAN.md

## Como aplicar os padrões neste projeto

- A **especificação** define o escopo e as regras de negócio do Kyra. Os **padrões** definem
  como o código é escrito.
- A stack ainda não está fechada: a especificação sugere PostgreSQL + PostGIS ou SQL Server, e
  Blazor ou React como frontend. Os padrões citam SQL Server e WinForms. **Não escolha sozinho:
  pergunte antes** e registre a decisão em `docs/adr/NNNN-titulo.md`.
- Valores monetários (custos, preços, tarifas) usam `decimal`. Distâncias, tempos e
  coordenadas usam `double`, com unidade explícita (`km`, `min`, `h`).
- A seção 9 dos padrões trata de engenharia estrutural. Ela não se aplica ao Kyra, exceto a
  regra de unidades explícitas e a de `double` vs `decimal`.
- Dados de clientes finais são pessoais (LGPD, RN07): nunca logar e permitir anonimização.

## Outros documentos (não pertencem ao Kyra)

`docs/steelflow/architecture.md` é a arquitetura do SteelFlow, outro projeto (estruturas de aço).
Não aplique as regras dele aqui.
