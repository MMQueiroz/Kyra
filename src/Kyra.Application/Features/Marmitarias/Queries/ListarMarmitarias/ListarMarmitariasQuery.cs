using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;

/// <summary>
/// Lista as marmitarias cadastradas, ordenadas pelo nome fantasia.
/// </summary>
public sealed record ListarMarmitariasQuery : IRequest<Result<IReadOnlyList<MarmitariaResumoDto>>>;
