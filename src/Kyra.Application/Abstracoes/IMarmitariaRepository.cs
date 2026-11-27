using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Application.Abstracoes;

/// <summary>
/// Acesso às marmitarias gravadas.
/// </summary>
public interface IMarmitariaRepository
{
    /// <summary>
    /// Inclui uma nova marmitaria; a gravação ocorre em <see cref="IUnitOfWork.SalvarAlteracoesAsync"/>.
    /// </summary>
    /// <param name="marmitaria">Marmitaria a incluir.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Tarefa da operação.</returns>
    Task AdicionarAsync(Marmitaria marmitaria, CancellationToken cancellationToken);

    /// <summary>
    /// Obtém uma marmitaria para leitura ou alteração.
    /// </summary>
    /// <param name="id">Identificador.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>A marmitaria, ou <see langword="null"/> se não existir.</returns>
    Task<Marmitaria?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Verifica se já existe marmitaria com o CNPJ.
    /// </summary>
    /// <param name="cnpj">CNPJ procurado.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns><see langword="true"/> se existir.</returns>
    Task<bool> ExisteComCnpjAsync(Cnpj cnpj, CancellationToken cancellationToken);

    /// <summary>
    /// Lista todas as marmitarias, ordenadas pelo nome fantasia.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>As marmitarias.</returns>
    Task<IReadOnlyList<Marmitaria>> ListarAsync(CancellationToken cancellationToken);
}
