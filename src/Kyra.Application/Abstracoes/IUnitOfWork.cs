namespace Kyra.Application.Abstracoes;

/// <summary>
/// Confirma, numa única transação, as alterações feitas pelos repositórios.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Grava as alterações pendentes.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Tarefa da operação.</returns>
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}
