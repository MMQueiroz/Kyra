using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Kyra.Api.Middlewares;

/// <summary>
/// Converte exceções não tratadas (bugs, falhas de infraestrutura) em 500 com <see cref="ProblemDetails"/>,
/// sem expor detalhes internos ao cliente.
/// </summary>
public sealed partial class TratadorGlobalDeExcecoes : IExceptionHandler
{
    private readonly ILogger<TratadorGlobalDeExcecoes> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    /// <summary>
    /// Cria uma instância de <see cref="TratadorGlobalDeExcecoes"/>.
    /// </summary>
    /// <param name="logger">Logger.</param>
    /// <param name="problemDetailsService">Serviço que escreve o <see cref="ProblemDetails"/>.</param>
    public TratadorGlobalDeExcecoes(ILogger<TratadorGlobalDeExcecoes> logger, IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        RegistrarErro(_logger, httpContext.Request.Method, httpContext.Request.Path, exception);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erro inesperado ao processar a requisição.",
            },
        });
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Erro não tratado em {Metodo} {Caminho}")]
    private static partial void RegistrarErro(ILogger logger, string metodo, string caminho, Exception exception);
}
