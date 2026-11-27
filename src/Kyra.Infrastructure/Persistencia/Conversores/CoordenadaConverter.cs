using Kyra.Domain.ObjetosDeValor;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;

namespace Kyra.Infrastructure.Persistencia.Conversores;

/// <summary>
/// Grava <see cref="Coordenada"/> como ponto PostGIS em WGS 84 (SRID 4326).
/// </summary>
public sealed class CoordenadaConverter : ValueConverter<Coordenada, Point>
{
    /// <summary>
    /// Identificador do sistema de referência WGS 84, usado por GPS e pelo OpenStreetMap.
    /// </summary>
    public const int SridWgs84 = 4326;

    /// <summary>
    /// Cria uma instância de <see cref="CoordenadaConverter"/>.
    /// </summary>
    public CoordenadaConverter()
        : base(
            coordenada => new Point(coordenada.Longitude, coordenada.Latitude) { SRID = SridWgs84 },
            ponto => new Coordenada(ponto.Y, ponto.X))
    {
    }
}
