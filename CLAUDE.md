# CLAUDE.md — Padrões de Desenvolvimento

> **Especificação do software (leitura obrigatória, carregada em toda sessão):**
> @docs/marmitas/especificacao-software-orcamento-marmitas-retornaveis.md

> Este arquivo define as regras obrigatórias para qualquer código gerado neste repositório.
> Escreva como um desenvolvedor sênior: código simples, previsível, testável e consistente.
> **Em caso de dúvida entre "rápido" e "correto", escolha o correto. Em caso de dúvida sobre a regra, pergunte antes de implementar.**

---

## 1. Stack e contexto

- **Linguagem:** C# (versão mais recente suportada pelo SDK do projeto), `nullable` habilitado
- **Backend:** ASP.NET Core Web API, CQRS com MediatR, FluentValidation
- **Desktop:** WinForms (camada de apresentação apenas)
- **Banco:** SQL Server (EF Core para escrita; Dapper permitido para consultas de leitura pesadas)
- **Testes:** xUnit + FluentAssertions + NSubstitute
- **Domínio:** engenharia estrutural — precisão numérica e unidades importam (ver seção 9)

> **Kyra:** a interface é **web (Blazor)**, não WinForms, e o banco é **PostgreSQL**, não SQL Server,
> hospedado no Render. Detalhes em `docs/adr/0001-stack-do-kyra.md`.

---

## 2. Fluxo de trabalho obrigatório

1. **Planeje antes de codar.** Para qualquer tarefa que crie ou altere mais de 2 arquivos, apresente primeiro:
   - lista de arquivos a criar/alterar (com caminho completo);
   - responsabilidade de cada classe em uma linha;
   - dúvidas ou decisões de arquitetura em aberto.
   Só implemente após aprovação.
2. **Siga o código existente.** Antes de criar algo novo, procure uma feature semelhante no projeto e replique sua estrutura. A feature de referência é `src/Kyra.Application/Features/Marmitarias/` (com o controller `src/Kyra.Api/Controllers/MarmitariasController.cs`, a persistência em `src/Kyra.Infrastructure/Persistencia/` e os testes correspondentes).
3. **Mudanças pequenas e focadas.** Não refatore código fora do escopo da tarefa. Se encontrar um problema, aponte-o ao final em vez de corrigi-lo silenciosamente.
4. **Valide antes de entregar.** Rode `dotnet build` e `dotnet test`. Zero warnings, zero erros. Não entregue código que não compila.
5. **Ao final**, liste: arquivos alterados, decisões tomadas e qualquer ponto que mereça revisão humana.

---

## 3. Organização de arquivos — REGRAS RÍGIDAS

- **Uma classe, record, interface ou enum por arquivo.** Sem exceções.
- **O nome do arquivo é exatamente o nome do tipo.** `CriarVigaCommand.cs` contém `CriarVigaCommand`.
- **PROIBIDO criar classes, records, enums ou interfaces aninhados** (tipos dentro de tipos). Isso inclui:
  - DTOs de resposta dentro do Handler;
  - `Command` e `Handler` no mesmo arquivo;
  - enums auxiliares dentro de entidades;
  - classes `Result`/`Response` dentro de Controllers.
  Cada um vai para seu próprio arquivo.
- **Namespace = estrutura de pastas.** Use *file-scoped namespace* (`namespace X.Y;`).
- **Sem arquivos "Utils", "Helpers", "Common" genéricos.** Se precisar de um utilitário, dê um nome que descreva o que ele faz (`ConversorDeUnidades`, `CalculadoraDeInercia`).
- **Ordem dentro da classe:** constantes → campos privados → construtor → propriedades → métodos públicos → métodos privados.

---

## 4. Arquitetura (Clean Architecture + Vertical Slices)

```
src/
├── Projeto.Domain/            # Entidades, Value Objects, regras de negócio puras. ZERO dependências externas.
├── Projeto.Application/       # Casos de uso (CQRS), interfaces de repositórios/serviços, validações.
│   └── Features/
│       └── {Feature}/
│           ├── Commands/
│           │   └── {Acao}/
│           │       ├── {Acao}Command.cs
│           │       ├── {Acao}CommandHandler.cs
│           │       ├── {Acao}CommandValidator.cs
│           │       └── {Acao}Response.cs
│           └── Queries/
│               └── {Consulta}/
│                   ├── {Consulta}Query.cs
│                   ├── {Consulta}QueryHandler.cs
│                   └── {Consulta}Dto.cs
├── Projeto.Infrastructure/    # EF Core, Dapper, integrações externas (ex.: STRAP), arquivos, e-mail.
├── Projeto.Api/               # Controllers finos, middlewares, configuração de DI.
└── Projeto.Desktop/           # WinForms. Apenas UI; consome a API ou a Application.
tests/
├── Projeto.Domain.Tests/
├── Projeto.Application.Tests/
└── Projeto.Api.IntegrationTests/
```

### Regras de dependência
- `Domain` não referencia nenhum outro projeto.
- `Application` referencia apenas `Domain`.
- `Infrastructure` implementa interfaces definidas em `Application`.
- `Api` e `Desktop` só falam com `Application` (via MediatR ou cliente HTTP). **Nunca acessam o banco diretamente.**

---

## 5. Regras por camada

### Domain
- Entidades com construtores que garantem estado válido. Setters `private` ou `init`.
- Regras de negócio ficam **na entidade ou em serviços de domínio**, nunca em Handlers ou Controllers.
- Use **Value Objects** para conceitos com unidade ou regra própria (`Comprimento`, `Tensao`, `Momento`, `Perfil`).
- Sem atributos de EF Core, JSON ou qualquer framework nas entidades.

### Application
- Um Handler = um caso de uso. Handler **orquestra**, não calcula: delega para o domínio.
- Todo Command tem um Validator (FluentValidation), registrado via pipeline behavior.
- Commands e Queries são `record` imutáveis.
- Handlers retornam `Result<T>` (padrão Result) para falhas de negócio esperadas. **Não use exceções para controle de fluxo.**
- Queries nunca alteram estado.

### Infrastructure
- Configuração de EF Core via `IEntityTypeConfiguration<T>`, uma classe por entidade, em arquivos próprios.
- Strings de conexão e segredos **somente** via configuração/variáveis de ambiente. Nunca no código.
- Integrações externas encapsuladas atrás de uma interface definida em `Application`.

### Api
- Controllers com no máximo: receber request → `_mediator.Send(...)` → mapear resultado para HTTP.
- Sem lógica de negócio, sem acesso a `DbContext`, sem `try/catch` genérico (use middleware global de exceções).
- Retornos padronizados com `ProblemDetails` para erros.

### Desktop (WinForms)
- Forms contêm **apenas** código de UI (binding, eventos, exibição).
- Lógica de tela em um *Presenter* ou *ViewModel* separado (padrão MVP), testável sem UI.
- Nenhum cálculo, regra de negócio ou SQL dentro de `Form`.
- Chamadas longas são `async`; nunca bloqueie a thread de UI (`.Result`, `.Wait()` proibidos).
- Não edite manualmente arquivos `*.Designer.cs`.

---

## 6. Convenções de código

### Nomenclatura
| Elemento | Padrão | Exemplo |
|---|---|---|
| Classes, records, métodos, propriedades | PascalCase | `CalcularMomentoFletor` |
| Interfaces | `I` + PascalCase | `IVigaRepository` |
| Campos privados | `_camelCase` | `_vigaRepository` |
| Parâmetros e variáveis locais | camelCase | `vaoLivre` |
| Constantes | PascalCase | `ModuloElasticidadeAco` |
| Métodos assíncronos | sufixo `Async` | `ObterPorIdAsync` |
| Booleanos | prefixo `Is`/`Has`/`Can` ou `Eh`/`Possui`/`Pode` | `EhCompacta` |

- **Nomes descritivos e completos.** Sem abreviações obscuras (`calc`, `tmp`, `obj`, `x1`). Exceção: símbolos consagrados de norma em fórmulas (`fy`, `Wx`, `Lb`), desde que documentados.
- Escolha **um idioma por projeto** para nomes de domínio e mantenha-o. Termos técnicos de framework permanecem em inglês (`Handler`, `Repository`, `Command`).

### Estilo
- Métodos com no máximo ~30 linhas. Se passar, extraia métodos privados com nomes descritivos.
- No máximo 3 níveis de indentação. Use *early return* / *guard clauses*.
- No máximo 4 parâmetros por método. Acima disso, crie um objeto de parâmetros.
- `var` apenas quando o tipo é óbvio pelo lado direito.
- Sem números mágicos: use constantes nomeadas com referência à norma quando aplicável.
- Sem código comentado, sem `TODO` sem contexto, sem `Console.WriteLine` de debug.
- `async` até o fim: sem `.Result`, `.Wait()` ou `async void` (exceto event handlers de UI).
- Passe `CancellationToken` em toda cadeia assíncrona.
- Trate `null` explicitamente; respeite os avisos de nullable em vez de silenciá-los com `!`.

### Comentários
- Código deve ser autoexplicativo. Comente o **porquê**, não o **o quê**.
- Fórmulas de norma: comente a origem. Ex.: `// NBR 8800:2024, item 5.4.2.1 — momento fletor resistente`.
- XML docs (`///`) obrigatórios em APIs públicas de `Domain` e `Application`.

---

## 7. Princípios de design

- **SOLID**, com ênfase em responsabilidade única: se for difícil dar um nome à classe, ela faz coisas demais.
- **YAGNI:** não crie abstrações, interfaces ou parâmetros "para o futuro". Interface só quando houver mais de uma implementação ou necessidade de mock em teste.
- **Composição em vez de herança.** Herança no máximo em 1 nível, salvo justificativa.
- **Imutabilidade por padrão** (`record`, `init`, `readonly`).
- **Injeção de dependência via construtor** (primary constructor permitido). Nada de `new` em serviços nem Service Locator.
- **Sem estado estático mutável.**

---

## 8. Testes

- Toda regra de negócio e todo cálculo do domínio têm teste unitário.
- Nome do teste: `Metodo_Cenario_ResultadoEsperado`.
- Estrutura **Arrange / Act / Assert**, separada por linha em branco.
- Um comportamento por teste.
- Cálculos de engenharia: testar com valores de referência (exemplos resolvidos de norma, livro ou planilha validada), citando a fonte no teste.
- Comparações de `double` sempre com tolerância (`BeApproximately`).
- Handlers testados com dependências mockadas; repositórios testados em testes de integração.

---

## 9. Regras específicas de engenharia

- **Unidades explícitas.** Toda grandeza física deve deixar a unidade clara: no nome (`comprimentoMm`, `tensaoMPa`) ou, de preferência, por Value Object tipado.
- **Padronize as unidades internas** do sistema (ex.: kN, cm, MPa) e converta apenas nas bordas (entrada/saída).
- **Coeficientes de norma** (γ, φ, ψ etc.) em classes de constantes dedicadas, com referência ao item da norma.
- **Nenhuma fórmula duplicada.** Cada verificação normativa existe em um único lugar.
- Cálculos são **funções puras** sempre que possível: mesma entrada, mesma saída, sem efeitos colaterais.
- Use `double` para cálculo estrutural e `decimal` apenas para valores monetários.
- Terminologia: usar "estruturas mistas" (aço-concreto), não "estruturas compostas".

---

## 10. Segurança e dados

- Nunca concatenar SQL. Sempre parâmetros (EF Core ou Dapper com parâmetros).
- Nunca logar senhas, tokens ou dados pessoais.
- Validar toda entrada externa (API, arquivos importados, integrações).
- Segredos fora do repositório (`user-secrets`, variáveis de ambiente).

---

## 11. Git

- Commits pequenos e atômicos, em *Conventional Commits*: `feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`.
- Mensagem no imperativo, descrevendo o **porquê** quando não for óbvio.
- Não commitar arquivos gerados, `bin/`, `obj/`, `.vs/` ou segredos.

---

## 12. Checklist antes de entregar

- [ ] Uma classe por arquivo, nenhum tipo aninhado
- [ ] Arquivos nas pastas corretas e namespace = pasta
- [ ] Nenhuma regra de negócio em Controller, Form ou Handler
- [ ] Command tem Validator; Handler retorna `Result<T>`
- [ ] Sem números mágicos; fórmulas com referência à norma
- [ ] Unidades explícitas
- [ ] Testes criados/atualizados e passando
- [ ] `dotnet build` sem warnings
- [ ] Nada fora do escopo foi alterado
- [ ] Resumo final com arquivos alterados e pontos para revisão

---

## 13. Reforço automático (configurado no repositório)

Estas regras são verificadas no build; violações quebram a compilação:

- `.editorconfig` com convenções de nome e estilo em severidade `error`
- `Directory.Build.props` com:
  ```xml
  <Nullable>enable</Nullable>
  <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
  <AnalysisLevel>latest-recommended</AnalysisLevel>
  ```
- Analyzers: `StyleCop.Analyzers` (SA1402: um tipo por arquivo), `SonarAnalyzer.CSharp`, `Roslynator.Analyzers`

**Se o build reclamar de uma regra, corrija o código. Nunca suprima o aviso** (`#pragma warning disable`, `[SuppressMessage]`, `!`) sem justificativa explícita aprovada.
