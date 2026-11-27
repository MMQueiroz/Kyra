using Kyra.Application.Abstracoes;
using Kyra.Domain.Cadastros;
using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Queries.ObterMarmitariaPorId;

/// <summary>
/// Devolve o detalhe da marmitaria, se existir.
/// </summary>
public sealed class ObterMarmitariaPorIdQueryHandler : IRequestHandler<ObterMarmitariaPorIdQuery, Result<MarmitariaDto>>
{
    private readonly IMarmitariaRepository _marmitariaRepository;

    /// <summary>
    /// Cria uma instância de <see cref="ObterMarmitariaPorIdQueryHandler"/>.
    /// </summary>
    /// <param name="marmitariaRepository">Repositório de marmitarias.</param>
    public ObterMarmitariaPorIdQueryHandler(IMarmitariaRepository marmitariaRepository)
    {
        _marmitariaRepository = marmitariaRepository;
    }

    /// <inheritdoc />
    public async Task<Result<MarmitariaDto>> Handle(ObterMarmitariaPorIdQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        Marmitaria? marmitaria = await _marmitariaRepository.ObterPorIdAsync(request.Id, cancellationToken);

        return marmitaria is null
            ? Result.Failure<MarmitariaDto>(ErrosDeMarmitaria.NaoEncontrada(request.Id))
            : Result.Success(MapeadorDeMarmitaria.ParaDto(marmitaria));
    }
}
