# ADR 0001 — Stack do Kyra

- **Status:** aceita
- **Data:** 2026-11-27

## Contexto

Os padrões de desenvolvimento (`CLAUDE.md`) citam ASP.NET Core + WinForms + SQL Server. A
especificação sugere frontend web (Blazor ou React + Leaflet) e PostgreSQL + PostGIS ou
SQL Server. A aplicação será hospedada no Render (onrender.com), que oferece PostgreSQL
gerenciado e não oferece SQL Server.

## Decisão

| Tema | Escolha |
|---|---|
| Plataforma | .NET 8 (LTS) |
| Backend | ASP.NET Core Web API, CQRS com MediatR 12.x, FluentValidation |
| Frontend | Web, Blazor (`Kyra.Web`), consumindo a `Kyra.Api` por HTTP. Mapa com Leaflet |
| Banco | PostgreSQL (+ PostGIS para consultas geográficas), gerenciado pelo Render, via EF Core / Npgsql |
| Hospedagem | Render |
| Distâncias no MVP | Haversine × 1,3 (tortuosidade) e velocidade média urbana (especificação, 6.4). Serviço de rotas (OpenRouteService, OSRM ou Google) entra depois, atrás de uma interface na Application |
| Geocodificação | API pública do Nominatim (limite de 1 requisição/s), atrás de uma interface |
| Idioma do domínio | Português; termos de framework em inglês (`Handler`, `Command`, `Result`) |
| Testes | xUnit, FluentAssertions 6.x, NSubstitute, NetArchTest |

MediatR 12.x e FluentAssertions 6.x são as últimas versões com licença livre (Apache 2.0);
versões posteriores exigem licença comercial.

## Consequências

- As regras de WinForms do `CLAUDE.md` (seção 5, Desktop) não se aplicam; a camada de
  apresentação é o `Kyra.Web`, com a mesma exigência: nenhuma regra de negócio na interface.
- Onde o `CLAUDE.md` diz SQL Server, leia PostgreSQL.
- O OSRM e o Nominatim auto-hospedados ficam fora do Render por exigirem muita memória e os
  dados de mapa.
