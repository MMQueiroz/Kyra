namespace Kyra.Web.Components.Mapa;

/// <summary>
/// Ponto exibido no mapa, com o texto do balão.
/// </summary>
public sealed record MarcadorDoMapa(double Latitude, double Longitude, string Titulo);
