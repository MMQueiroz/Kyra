using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Totais médios das rotas de um dia de operação (todas as viagens do dia, coleta e entrega).
/// </summary>
/// <param name="DistanciaPorDia">Distância percorrida por dia.</param>
/// <param name="DuracaoPorDia">Tempo total por dia: direção, paradas, carga e descarga.</param>
public sealed record ResumoRotas(Distancia DistanciaPorDia, Duracao DuracaoPorDia);
