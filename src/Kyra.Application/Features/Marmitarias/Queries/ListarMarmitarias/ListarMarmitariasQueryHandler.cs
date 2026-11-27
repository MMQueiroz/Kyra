using Kyra.Application.Abstracoes;
using Kyra.Domain.Cadastros;
using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;

/// <summary>
/// Devolve o resumo de todas as marmitarias.
/// </summary>
public sealed class ListarMarmitariasQueryHandler
    : IRequestHandler<ListarMarmitariasQuery, Result<IReadOnlyList<MarmitariaResumoDto>>>
{
    private readonly IMarmitariaRepository _marmitariaRepository;

    /// <summary>
    /// Cria uma instância de <see cref="ListarMarmitariasQueryHandler"/>.
    /// </summary>
    /// <param name="marmitariaRepository">Repositório de marmitarias.</param>
    public ListarMarmitariasQueryHandler(IMarmitariaRepository marmitariaRepository)
    {
        _marmitariaRepository = marmitariaRepository;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MarmitariaResumoDto>>> Handle(
        ListarMarmitariasQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Marmitaria> marmitarias = await _marmitariaRepository.ListarAsync(cancellationToken);
        IReadOnlyList<MarmitariaResumoDto> resumos = [.. marmitarias.Select(MapeadorDeMarmitaria.ParaResumo)];

        return Result.Success(resumos);
    }
}
