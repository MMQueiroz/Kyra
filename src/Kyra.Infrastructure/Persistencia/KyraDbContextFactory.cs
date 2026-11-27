using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Kyra.Infrastructure.Persistencia;

/// <summary>
/// Cria o contexto para as ferramentas do EF (<c>dotnet ef migrations</c>).
/// Gerar migrações não conecta ao banco; aplicar usa a variável <c>KYRA_CONNECTION_STRING</c>.
/// </summary>
public sealed class KyraDbContextFactory : IDesignTimeDbContextFactory<KyraDbContext>
{
    private const string VariavelConnectionString = "KYRA_CONNECTION_STRING";
    private const string ConnectionStringSemBanco = "Host=localhost;Database=kyra";

    /// <inheritdoc />
    public KyraDbContext CreateDbContext(string[] args)
    {
        string connectionString = Environment.GetEnvironmentVariable(VariavelConnectionString) ?? ConnectionStringSemBanco;
        DbContextOptionsBuilder<KyraDbContext> opcoes = new();
        ConfiguracaoDoNpgsql.Configurar(opcoes, connectionString);

        return new KyraDbContext(opcoes.Options);
    }
}
