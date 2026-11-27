namespace Kyra.Domain.Custos;

/// <summary>
/// Volume mensal de marmitas e tamanho do pool de potes.
/// </summary>
/// <param name="MarmitasPorMes">Marmitas por mês típico.</param>
/// <param name="PotesNoPool">Potes em circulação (base, marmitarias e clientes).</param>
public sealed record ResultadoVolume(double MarmitasPorMes, int PotesNoPool);
