namespace Kyra.Domain.Resultados;

/// <summary>
/// Fábrica de <see cref="Result{T}"/>.
/// </summary>
public static class Result
{
    /// <summary>
    /// Cria um resultado de sucesso.
    /// </summary>
    /// <typeparam name="T">Tipo do valor.</typeparam>
    /// <param name="value">Valor produzido.</param>
    /// <returns>O resultado de sucesso.</returns>
    public static Result<T> Success<T>(T value) => new(value, null);

    /// <summary>
    /// Cria um resultado de falha.
    /// </summary>
    /// <typeparam name="T">Tipo do valor que seria produzido.</typeparam>
    /// <param name="error">Falha ocorrida.</param>
    /// <returns>O resultado de falha.</returns>
    public static Result<T> Failure<T>(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result<T>(default, error);
    }
}
