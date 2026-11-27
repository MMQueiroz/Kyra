namespace Kyra.Domain.Resultados;

/// <summary>
/// Resultado de uma operação que pode falhar por regra de negócio.
/// Exceções ficam reservadas para bugs e violações de invariante.
/// Crie instâncias com <see cref="Result.Success{T}(T)"/> e <see cref="Result.Failure{T}(Error)"/>.
/// </summary>
/// <typeparam name="T">Tipo do valor em caso de sucesso.</typeparam>
public sealed class Result<T>
{
    private readonly T? _value;

    /// <summary>
    /// Cria uma instância de <see cref="Result{T}"/>.
    /// </summary>
    /// <param name="value">Valor em caso de sucesso.</param>
    /// <param name="error">Falha, ou <see langword="null"/> em caso de sucesso.</param>
    internal Result(T? value, Error? error)
    {
        _value = value;
        Error = error;
    }

    /// <summary>
    /// Obtém um valor que indica se a operação teve sucesso.
    /// </summary>
    public bool IsSuccess => Error is null;

    /// <summary>
    /// Obtém a falha, ou <see langword="null"/> em caso de sucesso.
    /// </summary>
    public Error? Error { get; }

    /// <summary>
    /// Obtém o valor da operação.
    /// </summary>
    /// <exception cref="InvalidOperationException">Quando o resultado é uma falha.</exception>
    public T Value => Error is { } erro
        ? throw new InvalidOperationException($"Resultado com falha não possui valor: {erro.Codigo}.")
        : _value!; // seguro: em sucesso o valor sempre vem de Result.Success; T? existe só para a falha.
}
