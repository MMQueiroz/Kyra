# SteelFlow: Arquitetura

> Rascunho inicial. Tudo que cita versão de pacote, API de terceiros ou item de norma deve ser
> **verificado na fonte** antes de ser adotado.

## 1. Visão

Ferramenta única para projeto de estruturas de aço que:

1. Importa a arquitetura (IFC) e **propõe o lançamento estrutural** (IA ou regras).
2. Analisa (linear e segunda ordem), verifica barras e ligações pela **NBR 8800** e **AISC 360**.
3. **Gera as plantas** (locação/bases, montagem, elevações, cortes, detalhes, marcação, lista de materiais).
4. Mantém cada escolha como uma **decisão editável**: o engenheiro muda o que quiser, o sistema
   recalcula só o necessário e preserva o que ele travou.

Fora do escopo inicial: desenho de fabricação (shop drawings, DSTV/NC), estruturas de concreto,
ligações não padronizadas (o sistema sinaliza e o engenheiro resolve).

## 2. Princípios

- **Regra de dependência:** o código aponta para dentro. O domínio não conhece IA, IFC, DXF, banco, UI.
- **IA propõe, motor determinístico calcula.** Resultado reprodutível e auditável.
- **Decisões como objetos** com origem, justificativa, premissas e dependências.
- **Rastreabilidade** (ART, perícia): o que foi gerado, o que foi editado, qual versão rodou.
- **Validação contínua:** cada função normativa e o solver têm casos publicados de referência.
- **Funciona sem IA:** existe um proposer determinístico como baseline e alternativa.

## 3. Camadas e projetos .NET

```
┌────────────────────────────────────────────────────────────┐
│ Frameworks e drivers (plugáveis)                           │
│  xBIM · netDxf/ACadSharp · QuestPDF · LLM · SQLite/Postgres│
│  OpenSees (processo) · UI (Blazor/Avalonia/WPF) · CLI      │
├────────────────────────────────────────────────────────────┤
│ Adaptadores: SteelFlow.Adapters.*  + SteelFlow.Api         │
├────────────────────────────────────────────────────────────┤
│ Aplicação: SteelFlow.Application (casos de uso + ports)    │
├────────────────────────────────────────────────────────────┤
│ Domínio: SteelFlow.Domain  (+ Codes.* só dependem dele)    │
└────────────────────────────────────────────────────────────┘
```

Em C#, a regra de dependência é imposta **pelo compilador** (referências de projeto) e reforçada
por **testes de arquitetura** (NetArchTest.Rules ou ArchUnitNET, verificar o mais mantido).

| Projeto | Referencia | Pacotes externos |
|---|---|---|
| `Domain` | nada | só UnitsNet (exceção documentada) |
| `Application` | `Domain` | nenhum (ou só abstrações, p. ex. Microsoft.Extensions.* de abstração) |
| `Codes.Nbr8800`, `Codes.Aisc360` | `Domain` | nenhum |
| `Adapters.*` | `Application`, `Domain` | específicos de cada adaptador |
| `Api` (composition root) | todos | DI, hospedagem |

Solution:

```
SteelFlow.sln
Directory.Build.props        (Nullable, TreatWarningsAsErrors, versão do .NET, analyzers)
src/ ...                     (ver CLAUDE.md)
tests/ ...
docs/ (architecture.md, adr/)
```

## 4. Domínio

### 4.1 Entidades e value objects

`Project`, `Grid`, `Node`, `Member` (pilar, viga, contraventamento, terça), `Section`, `Material`,
`Support`, `Connection`, `LoadCase`, `LoadCombination`, `CheckResult`.

Value objects com unidade (`Length`, `Force`, `Moment`, `Stress`, `Area`...) para evitar o erro de
unidade silencioso. UnitsNet cobre isso; encapsule-o em `SteelFlow.Domain.Units` para poder
trocar depois.

### 4.2 Decision

Toda escolha de projeto é uma `Decision`. Esboço:

```csharp
public enum DecisionOrigin { Rule, Ai, Engineer }
public enum DecisionState  { Valid, Stale }

public readonly record struct DecisionId(Guid Value);

public sealed record Decision(
    DecisionId Id,
    string Kind,                          // "ColumnPosition", "ConnectionType", "Support"...
    IDecisionValue Value,                 // payload tipado por Kind
    DecisionOrigin Origin,
    string Rationale,
    IReadOnlyList<DecisionId> DependsOn,
    bool Locked,                          // editada/travada pelo engenheiro
    DecisionState State);
```

### 4.3 Grafo de dependências e invalidação

Quando uma decisão muda:

1. Marcam-se como `Stale` todas as decisões e artefatos derivados (análise, verificações,
   ligações, desenhos).
2. `RebuildAffected` recalcula apenas o necessário.
3. Decisões `Locked` não são sobrescritas: se entrarem em conflito com o recálculo, gera-se
   um **conflito** para o engenheiro resolver.
4. O resultado mostra o que mudou e quais verificações deixaram de passar.

Esta é a parte mais difícil e mais valiosa do sistema. Deve ter a cobertura de testes mais alta.

### 4.4 DesignCode

Norma não é só fórmula de barra: ela define também **como analisar**. A NBR 8800 usa
amplificação de esforços e forças nocionais; a AISC 360 tem o Método de Análise Direta, com
redução de rigidez e imperfeições. Por isso a interface devolve uma política de análise:

```csharp
public interface IDesignCode
{
    string Id { get; }                                   // "NBR8800:2008", "AISC360-22"
    AnalysisPolicy GetAnalysisPolicy(Structure s, DesignSituation situation);
    IReadOnlyList<LoadCombination> BuildCombinations(IReadOnlyList<LoadCase> cases);
    CheckResult CheckMember(Member m, MemberForces forces, AnalysisContext ctx);
    CheckResult CheckConnection(Connection c, ConnectionForces forces);
}
```

`AnalysisPolicy` define imperfeições, reduções de rigidez, necessidade de segunda ordem e
combinações. O solver apenas executa a política; não conhece norma.

Implementações: `Nbr8800Code`, `Aisc360LrfdCode`, `Aisc360AsdCode`. Ações de vento e
combinações em módulos próprios (`Nbr6123`, `Nbr8681`, `Asce7`).

Regra: cada método cita edição e item da norma em `<remarks>` e tem vetor de teste.
**Confira item, fórmula e coeficiente na norma. Não confie em memória, humana ou de IA.**

## 5. Aplicação

Casos de uso: `ProposeLayout`, `EditDecision`, `RebuildAffected`, `RunAnalysis`,
`RunMemberChecks`, `DesignConnections`, `GenerateDrawings`, `ImportIfc`, `ExportIfc`,
`RunValidationSuite`, `GenerateCalculationReport`.

Ports (definidos aqui, implementados nos adaptadores):

```csharp
public interface ILayoutProposerPort
{ Task<Result<LayoutProposal>> ProposeAsync(ProposalRequest request, CancellationToken ct); }

public interface ISolverPort
{ Task<Result<AnalysisResult>> SolveAsync(AnalysisModel model, AnalysisPolicy policy, CancellationToken ct); }

public interface IConnectionDesignerPort { /* ... */ }
public interface IDrawingRendererPort    { /* ... */ }
public interface IIfcGatewayPort         { /* ... */ }
public interface IProjectRepositoryPort  { /* ... */ }
public interface IDecisionLogPort        { /* ... */ }
```

Casos de uso recebem os ports por injeção de dependência; nunca instanciam adaptadores.

## 6. Adaptadores (candidatos a verificar)

| Necessidade | Candidatos em .NET | Observação |
|---|---|---|
| Solver | Solver próprio (pórtico 3D, MathNet.Numerics para álgebra linear) e/ou OpenSees chamado como processo (script Tcl gerado + leitura de resultados) | Comece com solver próprio linear + segunda ordem, validado contra benchmarks; OpenSees como comparativo |
| IFC | xBIM Toolkit | Verificar suporte a IFC4 e geometria necessária |
| DXF | netDxf ou ACadSharp | Comparar licença e maturidade |
| PDF | QuestPDF ou PDFsharp | Verificar licença para uso comercial |
| SVG | geração própria ou biblioteca | Útil para preview na UI |
| IA | SDK oficial da Anthropic para .NET ou HTTP direto | Saída com JSON validado por schema |
| Persistência | SQLite (início) + event store próprio, ou Marten/Postgres | Event sourcing no log de decisões |
| UI | Blazor (web, com three.js via interop), Avalonia ou WPF | Decidir depois do núcleo |
| Revit (futuro) | Revit API é .NET nativo | Vantagem do C#: plugin de Revit vira só mais um adaptador |

Licenças de pacotes e de normas precisam ser conferidas antes de uso comercial.

## 7. IA

- Fica atrás de `ILayoutProposerPort`. Devolve **proposta estruturada** (JSON validado), nunca
  números de cálculo.
- A proposta passa pelas validações do domínio e vira `Decision` com `Origin = Ai`.
- `RuleBasedLayoutProposer` (determinístico) é a baseline; ambos implementam o mesmo port e podem
  ser comparados nos benchmarks.
- Todo prompt e resposta relevante vai para o log (rastreabilidade), com cuidado com
  **confidencialidade** de projetos enviados a serviços externos.

## 8. Gerador de plantas

Pipeline em etapas:

1. **`DrawingSpec` (domínio):** o que desenhar, independente do formato.
2. **Projeção e layout:** modelo 3D → vistas 2D, organização das folhas (escala, carimbo).
3. **Anotação:** cotas, textos, marcas, com tratamento de colisão (parte mais trabalhosa).
4. **Renderers:** DXF, PDF e SVG atrás de `IDrawingRendererPort`.

Edições manuais ficam em **overrides** com IDs estáveis. Teste de regressão visual (comparação
de saídas) para evitar mudanças acidentais.

## 9. Persistência

Event sourcing no log de decisões: cada criação/edição/trava/invalidação é um evento. Dá
histórico, desfazer e trilha de auditoria. Snapshots do modelo derivado para desempenho.
Cada resultado guarda a **versão do software, da norma implementada e do solver** que o gerou.

## 10. Validação

Projeto `SteelFlow.Validation`, executado a cada versão:

- Exemplos publicados de livro e design examples da AISC.
- Casos de norma e problemas com solução analítica (vigas, pórticos, flambagem).
- Comparação com software consagrado, com tolerâncias documentadas.
- Regressão dos desenhos gerados.

Regra de ouro: **se um teste de referência falha, corrige-se o código, não o teste.**

## 11. Roadmap

1. Domínio, unidades, `Decision`, grafo de dependências, testes de arquitetura.
2. Solver (pórtico 3D linear + segunda ordem) validado contra benchmarks.
3. `Nbr8800Code` (barras), combinações e vento NBR 6123.
4. Proposer determinístico; depois proposer de IA.
5. Desenhos básicos + IFC.
6. Ligações padrão (chapa de topo, cantoneiras, chapa de base com chumbadores, emendas).
7. `Aisc360Code` como segunda implementação de `IDesignCode`.

## 12. Riscos e decisões em aberto

- **Escopo:** manter o MVP restrito a galpões em pórtico.
- **Modelo de dados único:** conversões perdem informação; IFC é troca, não fonte de verdade.
- **Segunda ordem e imperfeições:** definir cedo como `AnalysisPolicy` representa as duas normas.
- **Ligações:** verificação por componente tem muitos casos-limite; começar pelas padrão.
- **Direitos autorais:** normas ABNT e AISC; acesso legal às edições usadas.
- **Responsabilidade técnica:** o engenheiro assina; o sistema precisa gerar memorial rastreável.
- **Decisões a registrar em ADR:** UnitsNet no domínio, solver próprio vs OpenSees, biblioteca
  de DXF/PDF, estratégia de event store, tecnologia de UI.
