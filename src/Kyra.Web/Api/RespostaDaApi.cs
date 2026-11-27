namespace Kyra.Web.Api;

/// <summary>
/// Fábrica de <see cref="RespostaDaApi{T}"/>.
/// </summary>
public static class RespostaDaApi
{
    private static readonly IReadOnlyDictionary<string, string[]> _semErros = new Dictionary<string, string[]>();

    public static RespostaDaApi<T> Sucesso<T>(T valor) => new(valor, null, _semErros);

    public static RespostaDaApi<T> Falha<T>(string mensagem, IReadOnlyDictionary<string, string[]>? errosPorCampo = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mensagem);

        return new RespostaDaApi<T>(default, mensagem, errosPorCampo ?? _semErros);
    }
}
