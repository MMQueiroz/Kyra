# ADR 0003 — Interface web

- **Status:** aceita
- **Data:** 2026-11-27

## Contexto

A interface do Kyra é Blazor (ADR 0001). As telas da especificação (seção 10) usam tabelas,
formulários e mapas.

## Decisão

- **Blazor Interactive Server**: os componentes rodam no servidor; o navegador recebe as
  atualizações por SignalR.
- **MudBlazor** (MIT) como biblioteca de componentes.
- **O Web fala com o backend só por HTTP**, via clientes tipados (`Kyra.Web/Api/*ApiClient`).
  Ele não referencia Domain, Application, Infrastructure nem Api; um teste de arquitetura garante isso.
- **Modelos próprios no Web** (`Kyra.Web/Api/Modelos`), espelhando o JSON da API. O formulário
  usa uma classe editável (`MarmitariaFormulario`) por exigência do data binding, separada dos
  modelos de troca.
- **A validação fica na API.** O Web mostra, campo a campo, os erros do `ValidationProblemDetails`
  (`ErrosDeCampoDaApi`). Não há regra duplicada na interface.
- **Lógica de tela fora dos componentes**, em classes testáveis sem renderizar (`MarmitariaFormulario`,
  `FiltroDeMarmitarias`, `MarcadoresDeMarmitarias`, `ChamadaDaApi`). Os componentes são testados com bUnit.
- **Mapa**: Leaflet 1.9.4 (BSD-2), incluído em `wwwroot/lib/leaflet`, sem CDN, e blocos do
  OpenStreetMap. Componente reutilizável `MapaLeaflet` com interop JS em `wwwroot/js/mapa.js`.
- **Endereço da API** em `Api:UrlBase` (desenvolvimento: `http://localhost:5080`; servidor:
  variável `Api__UrlBase`).

## Consequências

- Rodar localmente exige os dois processos: Kyra.Api (porta 5080) e Kyra.Web (porta 5090).
- Os modelos do Web precisam acompanhar a API. Os testes do cliente HTTP e os testes de
  integração da API apontam divergências.
- A política de uso dos blocos do OpenStreetMap não permite tráfego alto. Em produção com muitos
  usuários, trocar por um provedor de blocos (ex.: MapTiler, Stadia) ou servidor próprio.
