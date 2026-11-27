using Microsoft.EntityFrameworkCore;

namespace Kyra.Infrastructure.Persistencia;

/// <summary>
/// Opções do EF Core para o PostgreSQL, usadas na aplicação e na geração de migrações.
/// </summary>
public static class ConfiguracaoDoNpgsql
{
    /// <summary>
    /// Configura o provedor Npgsql com PostGIS e nomes em snake_case.
    /// </summary>
    /// <param name="opcoes">Construtor de opções do contexto.</param>
    /// <param name="connectionString">String de conexão.</param>
    public static void Configurar(DbContextOptionsBuilder opcoes, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(opcoes);

        opcoes.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite())
            .UseSnakeCaseNamingConvention();
    }
}
