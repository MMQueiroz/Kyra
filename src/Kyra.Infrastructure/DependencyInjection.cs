using Kyra.Application.Abstracoes;
using Kyra.Infrastructure.Persistencia;
using Kyra.Infrastructure.Persistencia.Repositorios;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kyra.Infrastructure;

/// <summary>
/// Registro dos serviços de infraestrutura no contêiner de injeção de dependência.
/// </summary>
public static class DependencyInjection
{
    private const string NomeConnectionString = "Kyra";

    /// <summary>
    /// Registra o banco PostgreSQL e os repositórios.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <param name="configuration">Configuração; deve conter <c>ConnectionStrings:Kyra</c>.</param>
    /// <returns>A mesma coleção, para encadeamento.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        string connectionString = configuration.GetConnectionString(NomeConnectionString)
            ?? throw new InvalidOperationException(
                $"Configure a string de conexão 'ConnectionStrings:{NomeConnectionString}' (user-secrets ou variável de ambiente ConnectionStrings__{NomeConnectionString}).");

        services.AddDbContext<KyraDbContext>(opcoes => ConfiguracaoDoNpgsql.Configurar(opcoes, connectionString));
        services.AddScoped<IUnitOfWork>(provedor => provedor.GetRequiredService<KyraDbContext>());
        services.AddScoped<IMarmitariaRepository, MarmitariaRepository>();

        return services;
    }
}
