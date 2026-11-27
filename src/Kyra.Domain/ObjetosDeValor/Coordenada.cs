namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// Posição geográfica (WGS 84) em graus decimais.
/// </summary>
public readonly record struct Coordenada
{
    private const double LatitudeMaxima = 90d;
    private const double LongitudeMaxima = 180d;

    /// <summary>
    /// Cria uma instância de <see cref="Coordenada"/>.
    /// </summary>
    /// <param name="latitude">Latitude em graus, entre -90 e 90.</param>
    /// <param name="longitude">Longitude em graus, entre -180 e 180.</param>
    public Coordenada(double latitude, double longitude)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(latitude, -LatitudeMaxima);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(latitude, LatitudeMaxima);
        ArgumentOutOfRangeException.ThrowIfLessThan(longitude, -LongitudeMaxima);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(longitude, LongitudeMaxima);

        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Obtém a latitude em graus.
    /// </summary>
    public double Latitude { get; }

    /// <summary>
    /// Obtém a longitude em graus.
    /// </summary>
    public double Longitude { get; }
}
