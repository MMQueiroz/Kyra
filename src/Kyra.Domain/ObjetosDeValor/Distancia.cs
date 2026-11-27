namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// Distância em quilômetros. Nunca negativa.
/// </summary>
public readonly record struct Distancia
{
    private Distancia(double quilometros)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quilometros);
        if (!double.IsFinite(quilometros))
        {
            throw new ArgumentOutOfRangeException(nameof(quilometros), quilometros, "A distância deve ser finita.");
        }

        Quilometros = quilometros;
    }

    /// <summary>
    /// Obtém o valor em quilômetros.
    /// </summary>
    public double Quilometros { get; }

    /// <summary>
    /// Multiplica a distância por um fator não negativo.
    /// </summary>
    /// <param name="distancia">Distância.</param>
    /// <param name="fator">Fator multiplicador.</param>
    /// <returns>A distância multiplicada.</returns>
    public static Distancia operator *(Distancia distancia, double fator) => new(distancia.Quilometros * fator);

    /// <summary>
    /// Cria uma distância.
    /// </summary>
    /// <param name="quilometros">Valor em quilômetros.</param>
    /// <returns>A distância.</returns>
    public static Distancia DeQuilometros(double quilometros) => new(quilometros);

    /// <inheritdoc />
    public override string ToString() => $"{Quilometros:N1} km";
}
