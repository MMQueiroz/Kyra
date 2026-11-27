using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Queries.ObterMarmitariaPorId;

/// <summary>
/// Obtém o detalhe de uma marmitaria.
/// </summary>
/// <param name="Id">Identificador da marmitaria.</param>
public sealed record ObterMarmitariaPorIdQuery(Guid Id) : IRequest<Result<MarmitariaDto>>;
