# Especificação — Software de Orçamento do Serviço de Marmitas Retornáveis

> Versão 0.1 — rascunho para desenvolvimento
> Objetivo: simular, com dados reais de localização e consumo, o **custo real por marmita** do serviço de ciclo de embalagens retornáveis e, a partir dele, o **preço a cobrar da marmitaria**.

---

## 1. Visão geral do serviço

O prestador é dono dos potes e opera o ciclo completo:

```
 ┌──────────────┐   potes limpos    ┌──────────────┐   marmita vendida   ┌──────────────┐
 │  BASE        │ ────────────────► │  MARMITARIA  │ ──────────────────► │ CLIENTE FINAL│
 │ (lavagem +   │                   └──────────────┘                     └──────┬───────┘
 │  garagem)    │ ◄──────────────────────────────────────────────────────────────┘
 └──────────────┘              coleta dos potes sujos (rota do prestador)
```

1. A base entrega potes higienizados às marmitarias.
2. A marmitaria informa para quem vendeu (cliente final, endereço, quantidade).
3. O prestador coleta os potes sujos na casa/empresa do cliente final.
4. Os potes voltam à base, são lavados, inspecionados e o ciclo recomeça.

O software **não** opera o serviço no dia a dia (isso fica para uma fase futura). Nesta versão ele é um **simulador de orçamento**.

---

## 2. Objetivos do software

| # | Objetivo |
|---|---|
| O1 | Cadastrar marmitarias e seus clientes finais com localização e consumo médio |
| O2 | Cadastrar todos os custos fixos e variáveis da operação |
| O3 | Gerar rotas de coleta e entrega realistas a partir dos endereços |
| O4 | Calcular km, horas e paradas por rota, por dia e por mês |
| O5 | Calcular o custo por marmita, discriminado por componente |
| O6 | Calcular o preço sugerido para cada marmitaria (com margem e impostos) |
| O7 | Permitir criar e comparar cenários (ex.: +2 marmitarias, outro veículo, outra frequência de coleta) |

---

## 3. Glossário

| Termo | Definição |
|---|---|
| **Base** | Local da lavagem e garagem dos veículos. Ponto de início e fim das rotas |
| **Marmitaria** | Cliente B2B do serviço |
| **Cliente final** | Quem compra a marmita da marmitaria; ponto de coleta |
| **Pote** | Embalagem retornável (pote + tampa) |
| **Parada** | Visita a um endereço numa rota (coleta ou entrega) |
| **Ciclo** | Base → marmitaria → cliente final → base |
| **Pool de potes** | Total de potes em circulação (na base, nas marmitarias e nos clientes) |
| **Fator de giro** | Pool ÷ consumo semanal. Típico: 2,0 a 3,0 |
| **Cenário** | Conjunto de cadastros + parâmetros que gera um resultado de custo |

---

## 4. Módulos

1. Cadastro de marmitarias
2. Cadastro de clientes finais
3. Cadastro de recursos (base, veículos, equipe, equipamentos de lavagem, potes)
4. Cadastro de custos (fixos e variáveis)
5. Planejamento de rotas
6. Motor de cálculo de custos
7. Cenários e comparação
8. Relatórios e dashboard

---

## 5. Modelo de dados

### 5.1 Base
| Campo | Tipo | Obs. |
|---|---|---|
| Id | Guid | |
| Nome | string | |
| Endereço | string | |
| Latitude / Longitude | decimal | geocodificado |
| HorarioInicio / HorarioFim | time | janela de operação |

### 5.2 Marmitaria
| Campo | Tipo | Obs. |
|---|---|---|
| Id | Guid | |
| NomeFantasia, RazaoSocial, CNPJ | string | |
| Contato (nome, telefone, e-mail) | string | |
| Endereço | string | |
| Latitude / Longitude | decimal | geocodificado |
| TipoVenda | enum | `Assinatura`, `KitAvulso`, `Corporativo`, `Misto` |
| PrecoMedioMarmita | decimal | para calcular % do custo da embalagem no preço |
| CustoEmbalagemAtual | decimal | R$/unidade do descartável usado hoje |
| DiasEntregaPotes | lista de dias da semana | quando recebe potes limpos |
| JanelaRecebimento | time range | |
| Ativa | bool | |

### 5.3 Cliente final
| Campo | Tipo | Obs. |
|---|---|---|
| Id | Guid | |
| MarmitariaId | Guid | FK |
| Nome / Identificador | string | pode ser anonimizado (LGPD) |
| Tipo | enum | `PessoaFisica`, `Empresa`, `Condominio` |
| Endereço | string | |
| Latitude / Longitude | decimal | geocodificado |
| ConsumoMedioSemanal | int | marmitas/semana |
| FrequenciaColeta | enum | `Semanal`, `DuasVezesSemana`, `Diaria`, `Quinzenal` |
| DiasPreferidosColeta | lista de dias da semana | |
| JanelaColeta | time range | opcional |
| DeixaNaPortaria | bool | se `true`, tempo de parada menor |
| TempoParadaMin | int | sobrescreve o padrão |

> Um mesmo endereço pode ser cliente de mais de uma marmitaria. O roteirizador deve **agrupar paradas no mesmo endereço**.

### 5.4 Veículo
| Campo | Tipo | Obs. |
|---|---|---|
| Id | Guid | |
| Descrição | string | ex.: "Moto 160cc com baú", "Fiorino", "Bike elétrica de carga" |
| CapacidadePotes | int | potes sujos por viagem |
| ConsumoKmPorLitro (ou kWh/km) | decimal | |
| TipoEnergia | enum | `Gasolina`, `Etanol`, `Diesel`, `Eletrico` |
| PrecoEnergia | decimal | R$/L ou R$/kWh |
| ManutencaoPorKm | decimal | R$/km (óleo, pneus, revisões) |
| ValorAquisicao | decimal | |
| VidaUtilAnos | int | para depreciação |
| ValorResidual | decimal | |
| SeguroAnual, IPVAAnual, LicenciamentoAnual | decimal | |
| VelocidadeMediaUrbanaKmH | decimal | usado se não houver API de tempo |

### 5.5 Equipe
| Campo | Tipo | Obs. |
|---|---|---|
| Id | Guid | |
| Função | enum | `Motorista`, `OperadorLavagem`, `Administrativo` |
| TipoContratacao | enum | `CLT`, `PJ`, `Diaria` |
| SalarioOuValor | decimal | |
| EncargosPercentual | decimal | CLT: ~70–100% sobre salário |
| HorasMes | decimal | |
| BeneficiosMensais | decimal | VT, VR, etc. |

Custo-hora calculado: `(Salário × (1 + Encargos) + Benefícios) ÷ HorasMes`.

### 5.6 Equipamento de lavagem
| Campo | Tipo | Obs. |
|---|---|---|
| Id | Guid | |
| Descrição | string | ex.: "Lava-louças de capota" |
| PotesPorCiclo | int | potes + tampas por cesto |
| CiclosPorHora | int | |
| AguaPorCicloLitros | decimal | |
| EnergiaPorCicloKWh | decimal | |
| DetergentePorCicloR$ | decimal | inclui secante e sanitizante |
| ValorAquisicao, VidaUtilAnos, ManutencaoMensal | decimal | |

### 5.7 Pote
| Campo | Tipo | Obs. |
|---|---|---|
| Descrição | string | ex.: "PP 750 ml com tampa" |
| PrecoUnitario | decimal | |
| VidaUtilCiclos | int | ex.: 100 |
| TaxaPerdaPorCiclo | decimal | % que não volta ou é descartado por dano |
| CaucaoCobrada | bool | se `true`, perda é reembolsada pelo consumidor |
| ValorCaucao | decimal | |
| FatorGiro | decimal | pool ÷ consumo semanal |

### 5.8 Custos fixos genéricos
| Campo | Tipo | Exemplos |
|---|---|---|
| Descrição | string | aluguel, energia da base (parte fixa), internet, contador, software, seguro do imóvel, alvará/vigilância sanitária |
| ValorMensal | decimal | |
| CentroCusto | enum | `Lavagem`, `Logistica`, `Administrativo` |

### 5.9 Parâmetros do cenário
| Campo | Padrão sugerido | Obs. |
|---|---|---|
| SemanasPorMes | 4,33 | |
| DiasOperacaoSemana | 5 ou 6 | |
| TempoParadaPadraoMin | 3 (portaria) / 5 (porta) | |
| TempoCarregamentoBaseMin | 15 | por viagem |
| MargemLucro | 25% | |
| AliquotaImpostos | conforme regime (ex.: Simples) | |
| ReservaImprevistos | 5% | sobre o custo |
| FatorTrafego | 1,2 | multiplica tempos se usar velocidade média |

### 5.10 Cenário
| Campo | Tipo |
|---|---|
| Id, Nome, Descrição, DataCriação | |
| Lista de marmitarias e clientes incluídos | |
| Recursos e custos vinculados | |
| Parâmetros | |
| Resultado (snapshot do cálculo) | JSON |

---

## 6. Planejamento de rotas

### 6.1 Entradas
- Base (início e fim)
- Paradas de **coleta**: clientes finais que precisam de coleta naquele dia, com quantidade estimada de potes
- Paradas de **entrega**: marmitarias que recebem potes limpos naquele dia, com quantidade
- Veículos disponíveis (capacidade em potes)
- Janelas de horário e tempo de parada

### 6.2 Geração das paradas por dia
Para cada cliente final:
```
potes_por_coleta = ConsumoMedioSemanal ÷ coletas_por_semana
```
Distribuir as coletas nos `DiasPreferidosColeta`. Clientes no mesmo endereço viram **uma parada** com a soma dos potes.

Para cada marmitaria:
```
potes_entregues_por_semana = Σ consumo semanal dos seus clientes
potes_por_entrega = potes_entregues_por_semana ÷ nº de dias de entrega
```

### 6.3 Problema de roteirização
É um **Problema de Roteamento de Veículos com Capacidade e Janelas de Tempo** (CVRPTW), com coletas e entregas.

- Restrição de capacidade: potes sujos no veículo ≤ `CapacidadePotes`. Se exceder, o veículo volta à base para descarregar (nova viagem).
- Simplificação aceitável no MVP: rodar **entregas às marmitarias** e **coletas** como rotas separadas.
- Objetivo: minimizar tempo total (ou km).

### 6.4 Tecnologia sugerida
| Função | Opções |
|---|---|
| Geocodificação (endereço → lat/long) | Google Geocoding API, Nominatim (OpenStreetMap, gratuito) |
| Matriz de distância e tempo | Google Distance Matrix, OSRM (auto-hospedado, gratuito), OpenRouteService |
| Solver de rotas | Google OR-Tools (tem binding para .NET), VROOM |
| Mapa na interface | Leaflet + OpenStreetMap |

Fallback sem API: distância haversine × fator de tortuosidade (1,3) e velocidade média urbana.

### 6.5 Saídas por rota
- Sequência de paradas e mapa
- km totais
- tempo dirigindo + tempo em paradas + tempo de carga/descarga
- nº de paradas, potes coletados, potes entregues
- nº de viagens (retornos à base por capacidade)

---

## 7. Motor de cálculo

Todos os valores são calculados para **um mês típico**.

### 7.1 Volume
```
V = Σ ConsumoMedioSemanal (todos os clientes) × SemanasPorMes      [marmitas/mês]
Pool = Σ ConsumoMedioSemanal × FatorGiro                           [potes]
```

### 7.2 Logística (a partir das rotas)
```
km_mes    = Σ km das rotas do dia × dias de operação no mês
horas_mes = Σ horas das rotas do dia × dias de operação no mês

C_energia      = km_mes ÷ ConsumoKmPorLitro × PrecoEnergia
C_manutencao   = km_mes × ManutencaoPorKm
C_motorista    = horas_mes × custo_hora_motorista
                 (se CLT mensal fixo: salário integral, e o software mostra a ociosidade)
C_veiculo_fixo = depreciação mensal + (seguro + IPVA + licenciamento) ÷ 12

C_logistica = C_energia + C_manutencao + C_motorista + C_veiculo_fixo
```
Depreciação mensal = `(ValorAquisicao − ValorResidual) ÷ (VidaUtilAnos × 12)`

### 7.3 Lavagem
```
ciclos_mes   = V ÷ PotesPorCiclo
horas_maq    = ciclos_mes ÷ CiclosPorHora

C_insumos    = ciclos_mes × (AguaPorCiclo × tarifa_agua
                             + EnergiaPorCiclo × tarifa_energia
                             + DetergentePorCiclo)
C_mao_obra   = custo mensal dos operadores de lavagem
C_equip      = depreciação mensal + ManutencaoMensal

C_lavagem = C_insumos + C_mao_obra + C_equip
```
O software deve alertar se `horas_maq` exceder a capacidade disponível (precisa de 2ª máquina ou 2º turno).

### 7.4 Potes
```
ciclos_efetivos = 1 ÷ (TaxaPerdaPorCiclo + 1 ÷ VidaUtilCiclos)
C_potes_mes     = V × PrecoUnitario ÷ ciclos_efetivos
Se CaucaoCobrada: descontar a parcela de perda reembolsada pelo consumidor
Investimento inicial = Pool × PrecoUnitario   (exibir separadamente + payback)
```

### 7.5 Custos fixos gerais
```
C_fixos = Σ custos fixos genéricos
```

### 7.6 Resultado
```
Custo_total   = (C_logistica + C_lavagem + C_potes_mes + C_fixos) × (1 + ReservaImprevistos)
Custo_marmita = Custo_total ÷ V

Preco_marmita = Custo_marmita ÷ (1 − MargemLucro − AliquotaImpostos)
```

### 7.7 Rateio por marmitaria
Cada marmitaria tem um custo diferente (distância, densidade dos clientes, potes por parada). Rateio sugerido:

| Componente | Critério de rateio |
|---|---|
| Lavagem e potes | proporcional ao volume (marmitas) |
| Logística de coleta | proporcional ao **tempo** gasto nas paradas dos seus clientes + parcela do deslocamento (por km marginal ou por nº de paradas) |
| Logística de entrega | proporcional ao tempo/km das entregas para ela |
| Fixos gerais | proporcional ao volume |

Saída: **preço por marmita para cada marmitaria**, permitindo identificar clientes deficitários.

---

## 8. Indicadores (dashboard)

| Indicador | Por que importa |
|---|---|
| Custo por marmita (total e por componente) | resposta principal |
| Preço sugerido por marmitaria | proposta comercial |
| Potes por parada (média) | principal alavanca de custo |
| Paradas por hora | mede densidade da rota |
| km por marmita | eficiência logística |
| Ocupação do motorista e da máquina (%) | ociosidade = custo escondido |
| Custo da embalagem retornável ÷ preço da marmita (%) | argumento de venda |
| Diferença vs. descartável atual da marmitaria | argumento de venda |
| Investimento inicial e payback | viabilidade do negócio |
| Ponto de equilíbrio (marmitas/mês) | meta comercial |

---

## 9. Cenários e sensibilidade

- Duplicar um cenário e alterar qualquer cadastro/parâmetro.
- Comparação lado a lado de até 4 cenários.
- Análise de sensibilidade automática: variar ±20% em consumo, preço do combustível, taxa de perda, tempo de parada e mostrar o impacto no custo por marmita (gráfico tornado).
- Simulação "e se": adicionar marmitaria hipotética numa região e ver o custo marginal.

---

## 10. Telas (MVP)

1. **Painel** — resumo do cenário ativo e indicadores
2. **Marmitarias** — lista, formulário, mapa
3. **Clientes finais** — lista filtrável por marmitaria, importação via CSV/Excel, mapa de calor
4. **Recursos** — base, veículos, equipe, lavagem, potes
5. **Custos fixos**
6. **Parâmetros**
7. **Rotas** — gerar, ver no mapa por dia da semana, detalhes por rota
8. **Resultado** — custo por componente, por marmitaria, preço sugerido
9. **Cenários** — lista, duplicar, comparar
10. **Exportação** — relatório PDF/Excel da proposta para a marmitaria

---

## 11. Importação de dados

Modelo CSV de clientes finais:
```csv
marmitaria_cnpj;nome;tipo;endereco;consumo_semanal;frequencia_coleta;dias_coleta;deixa_portaria
12345678000199;Cliente 001;PessoaFisica;Rua X, 100 - Bairro, Porto Alegre - RS;10;Semanal;SEG;sim
```
O sistema geocodifica na importação e sinaliza endereços não encontrados para correção manual.

---

## 12. Regras de negócio

- RN01 — Cliente sem coordenadas válidas não entra na roteirização (fica pendente).
- RN02 — Paradas no mesmo endereço (tolerância de 30 m) são agrupadas.
- RN03 — Capacidade do veículo nunca pode ser excedida; o roteirizador cria viagens extras.
- RN04 — Clientes com menos de X potes por coleta (parâmetro, padrão 5) são sinalizados como "baixa eficiência".
- RN05 — Se o motorista é CLT mensal, o custo integral entra mesmo que as rotas não ocupem o mês todo; o sistema mostra a ociosidade.
- RN06 — Todo resultado é salvo como snapshot com data, para comparação histórica.
- RN07 — Dados de clientes finais são pessoais (LGPD): permitir anonimização e não exigir nome real.

---

## 13. Stack sugerida

| Camada | Sugestão |
|---|---|
| Backend | .NET 8/9 Web API, CQRS com MediatR, EF Core |
| Banco | PostgreSQL + PostGIS (consultas geográficas) ou SQL Server com tipo `geography` |
| Roteirização | Google OR-Tools (.NET) + OSRM em Docker |
| Geocodificação | Nominatim ou Google Geocoding |
| Frontend | Blazor ou React + Leaflet |
| Relatórios | QuestPDF / ClosedXML |

---

## 14. Roadmap

**MVP (fase 1)**
- Cadastros completos (marmitaria, cliente, recursos, custos, parâmetros)
- Importação CSV de clientes
- Geocodificação
- Roteirização simples (coletas e entregas separadas, sem janelas de tempo)
- Motor de cálculo e tela de resultado
- 1 cenário ativo

**Fase 2**
- Janelas de tempo e múltiplos veículos
- Cenários múltiplos e comparação
- Sensibilidade e ponto de equilíbrio
- Rateio por marmitaria e proposta em PDF

**Fase 3 (operação)**
- App do motorista (rota do dia, check-in de coleta)
- Controle do pool de potes (rastreio por QR code)
- Integração com sistemas das marmitarias para receber vendas automaticamente
- Controle de caução

---

## 15. Critérios de aceite do MVP

- [ ] Cadastrar 1 base, ≥ 3 marmitarias e ≥ 100 clientes finais (via CSV)
- [ ] Geocodificar ≥ 95% dos endereços automaticamente
- [ ] Gerar rotas diárias respeitando a capacidade do veículo
- [ ] Exibir km, horas, paradas e potes por rota
- [ ] Calcular custo por marmita discriminado em logística, lavagem, potes e fixos
- [ ] Calcular preço sugerido com margem e impostos
- [ ] Recalcular em < 30 s para até 1.000 clientes

---

## 16. Questões em aberto

1. Coletas e entregas serão sempre separadas ou uma rota pode misturar as duas?
2. Qual o tempo real de parada (portaria vs. porta)? Medir em campo.
3. Qual a capacidade real de potes sujos por veículo (moto, bike de carga, utilitário)?
4. Haverá caução? Quem administra o valor?
5. Regime tributário pretendido (impacta a alíquota no preço)?
6. A lavagem precisa de licença sanitária específica? Que layout mínimo?
7. Frequência de coleta ideal: semanal (mais potes por parada) vs. 2×/semana (menos potes parados no cliente, pool menor)?
