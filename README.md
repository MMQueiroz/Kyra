# Kyra

Simulador de orçamento do serviço de marmitas retornáveis: calcula o custo real por marmita e o
preço a cobrar de cada marmitaria. Especificação em
[`docs/marmitas/`](docs/marmitas/especificacao-software-orcamento-marmitas-retornaveis.md);
padrões de desenvolvimento em [`CLAUDE.md`](CLAUDE.md); decisões em [`docs/adr/`](docs/adr/).

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 16 com PostGIS. O jeito mais simples é o Docker:

```bash
docker run --name kyra-postgres -e POSTGRES_PASSWORD=kyra_local -p 5432:5432 -d postgis/postgis:16-3.4
```

  Sem Docker: instale o PostgreSQL e, no Windows, adicione o PostGIS pelo *Stack Builder*.

## Rodar a API

1. Informe a conexão (fica em user-secrets, fora do repositório):

```bash
dotnet user-secrets set "ConnectionStrings:Kyra" "Host=localhost;Database=kyra;Username=postgres;Password=kyra_local" --project src/Kyra.Api
```

2. Suba a API. Em desenvolvimento, o banco e as tabelas são criados automaticamente:

```bash
dotnet run --project src/Kyra.Api
```

3. A API responde em `http://localhost:5080`. Teste com o arquivo
   [`src/Kyra.Api/Kyra.Api.http`](src/Kyra.Api/Kyra.Api.http) (Visual Studio, Rider ou VS Code
   com a extensão REST Client) ou com `curl`:

```bash
curl http://localhost:5080/api/marmitarias
```

## Rodar a interface

Com a API rodando (seção anterior), abra outro terminal:

```bash
dotnet run --project src/Kyra.Web
```

O navegador abre em `http://localhost:5090`. Menu **Marmitarias**: lista com busca e mapa, cadastro e
edição. No formulário, clique no mapa para marcar a localização.

## Testes

```bash
dotnet test
```

Os testes de integração (`*.IntegrationTests`) usam um PostgreSQL real. Cada execução cria um
banco temporário e o apaga no fim, então o usuário precisa poder criar bancos. Informe a conexão,
sem o nome do banco:

- Linux/macOS: `export KYRA_TESTES_POSTGRES="Host=localhost;Username=postgres;Password=kyra_local"`
- PowerShell: `$env:KYRA_TESTES_POSTGRES="Host=localhost;Username=postgres;Password=kyra_local"`

## Estrutura

| Projeto | Papel |
|---|---|
| `src/Kyra.Domain` | entidades, objetos de valor e motor de cálculo; sem dependências externas |
| `src/Kyra.Application` | casos de uso (CQRS com MediatR), validações, interfaces de repositório |
| `src/Kyra.Infrastructure` | EF Core + PostgreSQL/PostGIS, migrações, repositórios |
| `src/Kyra.Api` | Web API (controllers finos, `ProblemDetails`) |
| `src/Kyra.Web` | interface Blazor com MudBlazor e Leaflet; fala com a API só por HTTP |

A feature de referência para novos cadastros é `src/Kyra.Application/Features/Marmitarias/`.

Nova migração após mudar o modelo:

```bash
dotnet ef migrations add NomeDaMigracao -p src/Kyra.Infrastructure -s src/Kyra.Infrastructure -o Persistencia/Migrations
```
