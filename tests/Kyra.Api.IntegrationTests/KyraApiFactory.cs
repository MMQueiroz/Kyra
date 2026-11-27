using Kyra.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Kyra.Api.IntegrationTests;

/// <summary>
/// Sobe a API em memória apontando para um banco PostgreSQL exclusivo, apagado no fim.
/// </summary>
public sealed class KyraApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string VariavelConexao = "KYRA_TESTES_POSTGRES";

    private readonly string _connectionString;

    public KyraApiFactory()
    {
        string conexaoBase = Environment.GetEnvironmentVariable(VariavelConexao)
            ?? throw new InvalidOperationException(
                $"Defina {VariavelConexao} com a conexão a um PostgreSQL com PostGIS, "
                + "ex.: Host=localhost;Username=postgres;Password=postgres (o usuário precisa poder criar bancos).");

        _connectionString = new NpgsqlConnectionStringBuilder(conexaoBase) { Database = $"kyra_testes_{Guid.NewGuid():N}" }
            .ConnectionString;
    }

    public Task InitializeAsync() => Task.CompletedTask;

    async Task IAsyncLifetime.DisposeAsync()
    {
        await using (AsyncServiceScope escopo = Services.CreateAsyncScope())
        {
            await escopo.ServiceProvider.GetRequiredService<KyraDbContext>().Database.EnsureDeletedAsync();
        }

        await DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Kyra", _connectionString);
        builder.UseSetting("Persistencia:AplicarMigracoesAoIniciar", "true");
    }
}
