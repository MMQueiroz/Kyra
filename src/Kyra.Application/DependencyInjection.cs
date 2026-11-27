using System.Globalization;
using FluentValidation;
using Kyra.Application.Comportamentos;
using Microsoft.Extensions.DependencyInjection;

namespace Kyra.Application;

/// <summary>
/// Registro dos serviços da camada de aplicação no contêiner de injeção de dependência.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os handlers (MediatR), a validação no pipeline e os validadores (FluentValidation) desta camada.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <returns>A mesma coleção, para encadeamento.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Configuração única do FluentValidation na inicialização: mensagens padrão em português.
        ValidatorOptions.Global.LanguageManager.Culture = CultureInfo.GetCultureInfo("pt-BR");

        services.AddMediatR(configuracao =>
        {
            configuracao.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            configuracao.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
