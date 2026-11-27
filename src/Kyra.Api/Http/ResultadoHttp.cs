using Kyra.Domain.Resultados;
using Microsoft.AspNetCore.Mvc;

namespace Kyra.Api.Http;

/// <summary>
/// Converte <see cref="Result{T}"/> em respostas HTTP, com <see cref="ProblemDetails"/> nas falhas.
/// </summary>
public static class ResultadoHttp
{
    /// <summary>
    /// Devolve a resposta de sucesso ou o <see cref="ProblemDetails"/> da falha.
    /// </summary>
    /// <typeparam name="T">Tipo do valor de sucesso.</typeparam>
    /// <param name="controller">Controller que atende o pedido.</param>
    /// <param name="resultado">Resultado do caso de uso.</param>
    /// <param name="sucesso">Resposta quando há sucesso.</param>
    /// <returns>A resposta HTTP.</returns>
    public static IActionResult ParaResposta<T>(
        this ControllerBase controller,
        Result<T> resultado,
        Func<T, IActionResult> sucesso)
    {
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(resultado);
        ArgumentNullException.ThrowIfNull(sucesso);

        return resultado.Error is { } erro ? ParaProblema(controller, erro) : sucesso(resultado.Value);
    }

    private static ObjectResult ParaProblema(ControllerBase controller, Error erro)
    {
        int status = erro.Tipo switch
        {
            TipoErro.Validacao => StatusCodes.Status400BadRequest,
            TipoErro.NaoEncontrado => StatusCodes.Status404NotFound,
            TipoErro.Conflito => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        ProblemDetails problema = erro.Campos is { } campos
            ? new ValidationProblemDetails(new Dictionary<string, string[]>(campos))
            : new ProblemDetails();
        problema.Status = status;
        problema.Title = erro.Mensagem;
        problema.Type = $"https://httpstatuses.io/{status}";
        problema.Extensions["codigo"] = erro.Codigo;

        return controller.StatusCode(status, problema);
    }
}
