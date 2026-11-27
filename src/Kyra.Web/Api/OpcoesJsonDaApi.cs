using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kyra.Web.Api;

/// <summary>
/// Formato JSON da Kyra.Api: nomes em camelCase e enums como texto.
/// </summary>
public static class OpcoesJsonDaApi
{
    /// <summary>
    /// Obtém as opções de serialização usadas em todas as chamadas.
    /// </summary>
    public static JsonSerializerOptions Padrao { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
}
