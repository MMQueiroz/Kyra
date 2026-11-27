using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Commands.AtualizarMarmitaria;

/// <summary>
/// Atualiza os dados editáveis de uma marmitaria. O CNPJ não muda.
/// </summary>
/// <param name="Id">Identificador da marmitaria.</param>
/// <param name="Dados">Novos dados.</param>
public sealed record AtualizarMarmitariaCommand(Guid Id, DadosMarmitariaInput Dados)
    : IRequest<Result<AtualizarMarmitariaResponse>>;
