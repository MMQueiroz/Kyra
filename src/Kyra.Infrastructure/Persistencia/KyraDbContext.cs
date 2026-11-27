using Kyra.Application.Abstracoes;
using Kyra.Domain.Cadastros;
using Kyra.Infrastructure.Persistencia.Conversores;
using Microsoft.EntityFrameworkCore;

namespace Kyra.Infrastructure.Persistencia;

/// <summary>
/// Sessão com o banco PostgreSQL do Kyra.
/// </summary>
public sealed class KyraDbContext : DbContext, IUnitOfWork
{
    /// <summary>
    /// Cria uma instância de <see cref="KyraDbContext"/>.
    /// </summary>
    /// <param name="options">Opções do contexto.</param>
    public KyraDbContext(DbContextOptions<KyraDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Obtém as marmitarias.
    /// </summary>
    public DbSet<Marmitaria> Marmitarias => Set<Marmitaria>();

    /// <inheritdoc />
    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken) => SaveChangesAsync(cancellationToken);

    /// <inheritdoc />
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);

        // Declarado aqui, antes da descoberta de tipos: senão o Npgsql trata o conjunto como array.
        configurationBuilder.Properties<IReadOnlySet<DayOfWeek>>()
            .HaveConversion<DiasDaSemanaConverter, DiasDaSemanaComparer>();
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KyraDbContext).Assembly);
    }
}
