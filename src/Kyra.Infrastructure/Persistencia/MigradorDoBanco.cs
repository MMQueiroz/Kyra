using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kyra.Infrastructure.Persistencia;

/// <summary>
/// Aplica as migrações pendentes do banco.
/// </summary>
public static class MigradorDoBanco
{
    /// <summary>
    /// Aplica as migrações pendentes usando o contexto registrado.
    /// </summary>
    /// <param name="servicos">Provedor de serviços da aplicação.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Tarefa da operação.</returns>
    public static async Task AplicarMigracoesAsync(IServiceProvider servicos, CancellationToken cancellationToken)
    {
        await using AsyncServiceScope escopo = servicos.CreateAsyncScope();
        KyraDbContext contexto = escopo.ServiceProvider.GetRequiredService<KyraDbContext>();
        await contexto.Database.MigrateAsync(cancellationToken);
    }
}
