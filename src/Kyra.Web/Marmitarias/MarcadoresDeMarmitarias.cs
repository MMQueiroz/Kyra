using Kyra.Web.Api.Modelos;
using Kyra.Web.Components.Mapa;

namespace Kyra.Web.Marmitarias;

/// <summary>
/// Converte a listagem em marcadores do mapa, ignorando as marmitarias sem localização.
/// </summary>
public static class MarcadoresDeMarmitarias
{
    public static IReadOnlyList<MarcadorDoMapa> De(IEnumerable<MarmitariaResumo> marmitarias)
    {
        ArgumentNullException.ThrowIfNull(marmitarias);

        return marmitarias
            .Select(marmitaria => marmitaria is { Latitude: { } latitude, Longitude: { } longitude }
                ? new MarcadorDoMapa(latitude, longitude, marmitaria.NomeFantasia)
                : null)
            .OfType<MarcadorDoMapa>()
            .ToList();
    }
}
