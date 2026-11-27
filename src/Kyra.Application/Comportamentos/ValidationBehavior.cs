using System.Reflection;
using FluentValidation;
using FluentValidation.Results;
using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Comportamentos;

/// <summary>
/// Executa os validadores do request antes do handler. Entrada inválida vira uma falha de
/// <see cref="TipoErro.Validacao"/> dentro do <see cref="Result{T}"/>, sem lançar exceção.
/// </summary>
/// <typeparam name="TRequest">Tipo do request.</typeparam>
/// <typeparam name="TResponse">Tipo da resposta; deve ser <see cref="Result{T}"/> quando houver validador.</typeparam>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const string CodigoErroValidacao = "Validacao";
    private const string MensagemErroValidacao = "Um ou mais campos são inválidos.";

    // Criada uma vez por tipo de resposta: chama Result.Failure<T> para o T de Result<T>.
    private static readonly Func<Error, TResponse>? _criarFalha = CriarFabricaDeFalha();

    private readonly IEnumerable<IValidator<TRequest>> _validadores;

    /// <summary>
    /// Cria uma instância de <see cref="ValidationBehavior{TRequest, TResponse}"/>.
    /// </summary>
    /// <param name="validadores">Validadores registrados para o request.</param>
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validadores)
    {
        _validadores = validadores;
    }

    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        List<ValidationFailure> falhas = await ValidarAsync(request, cancellationToken);
        if (falhas.Count == 0)
        {
            return await next();
        }

        if (_criarFalha is null)
        {
            throw new InvalidOperationException(
                $"{typeof(TRequest).Name} tem validador, mas sua resposta não é Result<T>.");
        }

        return _criarFalha(CriarErro(falhas));
    }

    private static Func<Error, TResponse>? CriarFabricaDeFalha()
    {
        Type tipoResposta = typeof(TResponse);
        if (!tipoResposta.IsGenericType || tipoResposta.GetGenericTypeDefinition() != typeof(Result<>))
        {
            return null;
        }

        MethodInfo failure = typeof(Result).GetMethod(nameof(Result.Failure), BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException("Result.Failure<T> não encontrado.");

        return failure.MakeGenericMethod(tipoResposta.GetGenericArguments()[0])
            .CreateDelegate<Func<Error, TResponse>>();
    }

    private static Error CriarErro(List<ValidationFailure> falhas)
    {
        var campos = falhas
            .GroupBy(falha => falha.PropertyName)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(falha => falha.ErrorMessage).ToArray());

        return new Error(TipoErro.Validacao, CodigoErroValidacao, MensagemErroValidacao) { Campos = campos };
    }

    private async Task<List<ValidationFailure>> ValidarAsync(TRequest request, CancellationToken cancellationToken)
    {
        ValidationContext<TRequest> contexto = new(request);
        ValidationResult[] resultados = await Task.WhenAll(
            _validadores.Select(validador => validador.ValidateAsync(contexto, cancellationToken)));

        return resultados.SelectMany(resultado => resultado.Errors).ToList();
    }
}
