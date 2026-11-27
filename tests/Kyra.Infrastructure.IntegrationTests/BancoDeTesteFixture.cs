using Kyra.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kyra.Infrastructure.IntegrationTests;

/// <summary>
/// Cria um banco PostgreSQL exclusivo para a classe de testes, aplica as migrações e o apaga no fim.
/// </summary>
public sealed class BancoDeTesteFixture : IAsyncLifetime
{
    private const string VariavelConexao = "KYRA_TESTES_POSTGRES";

    private readonly string _connectionString;

    public BancoDeTesteFixture()
    {
        string conexaoBase = Environment.GetEnvironmentVariable(VariavelConexao)
            ?? throw new InvalidOperationException(
                $"Defina {VariavelConexao} com a conexão a um PostgreSQL com PostGIS, "
                + "ex.: Host=localhost;Username=postgres;Password=postgres (o usuário precisa poder criar bancos).");

        _connectionString = new NpgsqlConnectionStringBuilder(conexaoBase) { Database = $"kyra_testes_{Guid.NewGuid():N}" }
            .ConnectionString;
    }

    public KyraDbContext CriarContexto()
    {
        DbContextOptionsBuilder<KyraDbContext> opcoes = new();
        ConfiguracaoDoNpgsql.Configurar(opcoes, _connectionString);

        return new KyraDbContext(opcoes.Options);
    }

    public async Task InitializeAsync()
    {
        await using KyraDbContext contexto = CriarContexto();
        await contexto.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using KyraDbContext contexto = CriarContexto();
        await contexto.Database.EnsureDeletedAsync();
    }
}
