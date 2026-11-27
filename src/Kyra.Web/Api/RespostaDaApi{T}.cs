namespace Kyra.Web.Api;

/// <summary>
/// Resultado de uma chamada à API: o valor, ou a mensagem e os erros por campo.
/// Crie com <see cref="RespostaDaApi.Sucesso{T}(T)"/> e <see cref="RespostaDaApi.Falha{T}(string, IReadOnlyDictionary{string, string[]})"/>.
/// </summary>
/// <typeparam name="T">Tipo do valor de sucesso.</typeparam>
public sealed class RespostaDaApi<T>
{
    internal RespostaDaApi(T? valor, string? mensagemDeErro, IReadOnlyDictionary<string, string[]> errosPorCampo)
    {
        Valor = valor;
        MensagemDeErro = mensagemDeErro;
        ErrosPorCampo = errosPorCampo;
    }

    /// <summary>
    /// Obtém um valor que indica se a chamada teve sucesso.
    /// </summary>
    public bool EhSucesso => MensagemDeErro is null;

    /// <summary>
    /// Obtém o valor em caso de sucesso.
    /// </summary>
    public T? Valor { get; }

    /// <summary>
    /// Obtém a mensagem de erro, ou <see langword="null"/> em caso de sucesso.
    /// </summary>
    public string? MensagemDeErro { get; }

    /// <summary>
    /// Obtém as mensagens por campo devolvidas pela validação da API.
    /// </summary>
    public IReadOnlyDictionary<string, string[]> ErrosPorCampo { get; }
}
