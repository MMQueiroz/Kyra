using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Kyra.Infrastructure.Persistencia.Conversores;

/// <summary>
/// Grava um conjunto de dias da semana como máscara de bits: bit 0 = domingo ... bit 6 = sábado
/// (ex.: segunda + quarta = 2 + 8 = 10).
/// </summary>
public sealed class DiasDaSemanaConverter : ValueConverter<IReadOnlySet<DayOfWeek>, int>
{
    private const int DiasPorSemana = 7;

    /// <summary>
    /// Cria uma instância de <see cref="DiasDaSemanaConverter"/>.
    /// </summary>
    public DiasDaSemanaConverter()
        : base(dias => ParaMascara(dias), mascara => DaMascara(mascara))
    {
    }

    /// <summary>
    /// Converte o conjunto em máscara de bits.
    /// </summary>
    /// <param name="dias">Dias da semana.</param>
    /// <returns>A máscara.</returns>
    public static int ParaMascara(IReadOnlySet<DayOfWeek> dias)
    {
        ArgumentNullException.ThrowIfNull(dias);

        return dias.Aggregate(0, (mascara, dia) => mascara | (1 << (int)dia));
    }

    /// <summary>
    /// Converte a máscara de bits em conjunto.
    /// </summary>
    /// <param name="mascara">Máscara gravada.</param>
    /// <returns>Os dias da semana.</returns>
    public static IReadOnlySet<DayOfWeek> DaMascara(int mascara)
    {
        return Enumerable.Range(0, DiasPorSemana)
            .Where(indice => (mascara & (1 << indice)) != 0)
            .Select(indice => (DayOfWeek)indice)
            .ToHashSet();
    }
}
