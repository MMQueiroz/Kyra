namespace Kyra.Domain.Resultados;

/// <summary>
/// Falha de negócio esperada, devolvida dentro de um <see cref="Result{T}"/>.
/// </summary>
/// <param name="Tipo">Natureza da falha.</param>
/// <param name="Codigo">Código estável, para tratamento programático (ex.: "Cenario.SemConsumo").</param>
/// <param name="Mensagem">Descrição legível para o usuário.</param>
public sealed record Error(TipoErro Tipo, string Codigo, string Mensagem)
{
    /// <summary>
    /// Obtém as mensagens por campo, quando a falha é de validação de entrada.
    /// </summary>
    public IReadOnlyDictionary<string, string[]>? Campos { get; init; }
}
