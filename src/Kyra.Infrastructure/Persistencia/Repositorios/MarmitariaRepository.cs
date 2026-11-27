using Kyra.Application.Abstracoes;
using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;
using Microsoft.EntityFrameworkCore;

namespace Kyra.Infrastructure.Persistencia.Repositorios;

/// <summary>
/// Repositório de marmitarias com EF Core.
/// </summary>
public sealed class MarmitariaRepository : IMarmitariaRepository
{
    private readonly KyraDbContext _contexto;

    /// <summary>
    /// Cria uma instância de <see cref="MarmitariaRepository"/>.
    /// </summary>
    /// <param name="contexto">Contexto do banco.</param>
    public MarmitariaRepository(KyraDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task AdicionarAsync(Marmitaria marmitaria, CancellationToken cancellationToken)
    {
        await _contexto.Marmitarias.AddAsync(marmitaria, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Marmitaria?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _contexto.Marmitarias.FirstOrDefaultAsync(marmitaria => marmitaria.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExisteComCnpjAsync(Cnpj cnpj, CancellationToken cancellationToken)
    {
        return _contexto.Marmitarias.AnyAsync(marmitaria => marmitaria.Cnpj == cnpj, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Marmitaria>> ListarAsync(CancellationToken cancellationToken)
    {
        return await _contexto.Marmitarias
            .AsNoTracking()
            .OrderBy(marmitaria => marmitaria.NomeFantasia)
            .ToListAsync(cancellationToken);
    }
}
