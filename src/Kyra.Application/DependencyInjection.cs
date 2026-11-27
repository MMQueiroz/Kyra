using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Kyra.Application;

/// <summary>
/// Registro dos serviços da camada de aplicação no contêiner de injeção de dependência.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os handlers (MediatR) e os validadores (FluentValidation) desta camada.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <returns>A mesma coleção, para encadeamento.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddMediatR(configuracao => configuracao.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
