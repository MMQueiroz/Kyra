namespace Kyra.Web.Api;

/// <summary>
/// Localiza a mensagem de erro de um campo do formulário entre os erros devolvidos pela API.
/// A API nomeia os campos pelo caminho no request (ex.: "Dados.NomeFantasia"); a busca aceita só o nome final.
/// </summary>
public sealed class ErrosDeCampoDaApi
{
    private readonly IReadOnlyDictionary<string, string[]> _erros;

    public ErrosDeCampoDaApi(IReadOnlyDictionary<string, string[]> erros)
    {
        ArgumentNullException.ThrowIfNull(erros);

        _erros = erros;
    }

    public static ErrosDeCampoDaApi Nenhum { get; } = new(new Dictionary<string, string[]>());

    public bool PossuiErro(string campo) => Mensagem(campo) is not null;

    public string? Mensagem(string campo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(campo);

        string[]? mensagens = _erros
            .Where(erro => erro.Key.Equals(campo, StringComparison.OrdinalIgnoreCase)
                || erro.Key.EndsWith($".{campo}", StringComparison.OrdinalIgnoreCase))
            .Select(erro => erro.Value)
            .FirstOrDefault();

        return mensagens is { Length: > 0 } ? string.Join(" ", mensagens) : null;
    }
}
