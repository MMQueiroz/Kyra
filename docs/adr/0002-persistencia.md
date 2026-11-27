# ADR 0002 — Persistência

- **Status:** aceita
- **Data:** 2026-11-27

## Contexto

O Kyra grava os cadastros no PostgreSQL (ADR 0001). O domínio usa objetos de valor
(`Dinheiro`, `Cnpj`, `Coordenada`, conjuntos de dias) e não pode conhecer o EF Core.

## Decisão

- **EF Core 8 + Npgsql**, nomes em `snake_case` (EFCore.NamingConventions).
- **Mapeamento só na Infrastructure**: uma `IEntityTypeConfiguration<T>` por entidade e um
  `ValueConverter` por objeto de valor. A entidade tem um construtor privado sem parâmetros,
  usado apenas pelo EF.
- **Objetos de valor no banco:**

  | Tipo | Coluna |
  |---|---|
  | `Dinheiro` | `numeric(12,4)` |
  | `Cnpj` | `character(14)`, sem máscara, índice único |
  | `Coordenada` | `geography(point, 4326)` (PostGIS), para cálculos em metros (ex.: RN02, 30 m) |
  | Conjunto de dias da semana | `integer` com máscara de bits (bit 0 = domingo). Declarado em `ConfigureConventions`, porque o Npgsql trataria o conjunto como array |
  | `Contato`, `JanelaHorario` | colunas na própria tabela (owned types), nulas quando ausentes |

- **Migrações** versionadas em `src/Kyra.Infrastructure/Persistencia/Migrations`. Em
  desenvolvimento, a API as aplica ao iniciar (`Persistencia:AplicarMigracoesAoIniciar`).
- **Conexão** em `ConnectionStrings:Kyra`, vinda de user-secrets (local) ou variável de ambiente
  `ConnectionStrings__Kyra` (servidor). Nunca no repositório.
- **Validação sem exceção**: o `ValidationBehavior` do MediatR devolve falha de validação dentro do
  `Result<T>`. A falha é criada a partir do tipo `Result<T>` uma única vez por tipo de resposta
  (reflexão), porque a alternativa com membro `static abstract` de interface exigiria suprimir a
  regra CA1000.
- **Testes de integração** contra PostgreSQL real, indicado pela variável `KYRA_TESTES_POSTGRES`;
  cada classe de teste cria e apaga seu próprio banco.

## Consequências

- Corridas no cadastro com o mesmo CNPJ ao mesmo tempo são barradas pelo índice único, mas hoje
  resultam em erro 500, não 409. Tratar quando houver uso concorrente real.
- O Render fornece a conexão na variável `DATABASE_URL`, em formato de URI; a conversão para o
  formato do Npgsql será feita na etapa de deploy.
