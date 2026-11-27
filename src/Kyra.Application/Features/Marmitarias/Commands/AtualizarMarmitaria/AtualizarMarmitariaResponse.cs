namespace Kyra.Application.Features.Marmitarias.Commands.AtualizarMarmitaria;

/// <summary>
/// Resposta da atualização de marmitaria.
/// </summary>
/// <param name="Id">Identificador da marmitaria atualizada.</param>
public sealed record AtualizarMarmitariaResponse(Guid Id);
