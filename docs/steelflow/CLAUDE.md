# SteelFlow

Software de projeto de **estruturas de aço** (NBR 8800 e AISC 360) em que a IA propõe o lançamento
estrutural, motores determinísticos calculam e verificam, e o **engenheiro edita qualquer decisão**
com rastreabilidade. Linguagem: **C# / .NET**. Arquitetura: **Clean Architecture**.

Documento completo de arquitetura: `docs/architecture.md` (leia antes de mudanças estruturais).

## Regras que nunca se quebram

1. **Regra de dependência.** Referências de projeto só apontam para dentro:
   `Domain` ← `Application` ← `Adapters.*` / `Api` / `UI`. `Codes.*` depende apenas de `Domain`.
   O `Domain` não referencia IFC, DXF, LLM, banco, solver nem UI. Violação = build quebrado
   (existem testes de arquitetura em `tests/SteelFlow.Architecture.Tests`).
2. **A IA não calcula.** A IA só propõe, via `ILayoutProposerPort`, uma proposta estruturada
   (JSON validado por schema). Cálculo e verificação são sempre determinísticos e reprodutíveis.
3. **Decisões são objetos.** Posição de pilar, tipo de ligação, vinculação etc. são `Decision`
   com origem (`Rule`, `Ai`, `Engineer`), justificativa, premissas e dependências.
   Decisão com `Locked = true` **nunca** é sobrescrita por IA ou regeneração.
4. **Unidades tipadas.** Nenhum `double` solto para força, comprimento, tensão ou momento no
   domínio. Use os value objects de `SteelFlow.Domain.Units`.
5. **Toda função normativa** cita norma, edição e item no comentário XML (`<remarks>`), e tem
   teste com caso publicado (exemplo de livro, design example AISC, exemplo de norma).
   Nunca invente item, fórmula ou coeficiente: se não souber, deixe `NotImplementedException`
   com um `// TODO(verificar na norma)` e avise.
6. **Desenho é vista derivada do modelo.** Edições manuais ficam em camada de *overrides*
   ligada a IDs estáveis, para sobreviver à regeneração.
7. **Não incluir texto de normas** (ABNT, AISC) no repositório, em skills ou em comentários
   além de referência de item. Implementa-se a verificação, não se copia a norma.

## Estrutura da solution

```
src/
  SteelFlow.Domain/            entidades, value objects, Decision, grafo, IDesignCode
  SteelFlow.Application/       casos de uso e ports (interfaces)
  SteelFlow.Codes.Nbr8800/     implementação de IDesignCode (só depende de Domain)
  SteelFlow.Codes.Aisc360/     idem
  SteelFlow.Adapters.Solver/   solver próprio e/ou ponte para OpenSees
  SteelFlow.Adapters.Ifc/      xBIM
  SteelFlow.Adapters.Drawing/  DXF / PDF / SVG
  SteelFlow.Adapters.Ai/       proposer LLM + proposer determinístico
  SteelFlow.Adapters.Persistence/  event store
  SteelFlow.Api/               composition root (DI)
tests/
  SteelFlow.Domain.Tests/  SteelFlow.Application.Tests/  SteelFlow.Codes.Tests/
  SteelFlow.Architecture.Tests/  SteelFlow.Validation/ (benchmarks)
docs/
```

## Convenções de código

- .NET LTS atual, `Nullable` habilitado, `TreatWarningsAsErrors` ligado, `ImplicitUsings` ligado.
- Tipos de domínio **imutáveis** (`record`, `readonly struct`, `init`); mutação só via eventos
  de decisão.
- Erros esperados de negócio retornam `Result<T>`; exceção só para bug ou violação de invariante.
- Interfaces de ports terminam em `Port` (`ISolverPort`). Implementações dizem a tecnologia
  (`OpenSeesSolverAdapter`).
- Async com `CancellationToken` nos ports que fazem I/O ou chamam IA.
- Nomes de tipos e membros em inglês; comentários e docs em português.
- Testes: xUnit. Nome no padrão `Metodo_Cenario_Resultado`. Casos normativos usam
  `[Theory]` com os dados do exemplo publicado e a **fonte citada** em comentário.
- Antes de adicionar pacote NuGet ao `Domain`: não adicionar (única exceção documentada: UnitsNet).

## Comandos

```
dotnet build
dotnet test
dotnet test tests/SteelFlow.Architecture.Tests
dotnet test tests/SteelFlow.Validation      # benchmarks de validação
dotnet format --verify-no-changes
```

Rode `dotnet build` e `dotnet test` antes de dar uma tarefa como concluída.

## Como trabalhar neste repositório

- Para tarefa que toca mais de um projeto, **proponha um plano e espere aprovação** antes de codar.
- Trabalhe em passos pequenos: testes primeiro, depois implementação, commit por etapa.
- Ao criar um novo adaptador, defina/ajuste o port em `Application` primeiro.
- Ao criar um novo `IDesignCode`, siga o padrão do existente e inclua vetores de teste.
- Se um resultado numérico parecer estranho, **não ajuste o teste para passar**: reporte e investigue.
- Registre decisões arquiteturais relevantes em `docs/adr/NNNN-titulo.md`.

## Escopo atual (MVP)

Galpão industrial em pórticos de aço: pilares, vigas, terças, contraventamentos, vento (NBR 6123),
NBR 8800 primeiro, AISC 360 depois. Ligações padrão por componente. Casos especiais ficam como
"sinalizado, engenheiro resolve". Desenho de projeto (não de fabricação).
