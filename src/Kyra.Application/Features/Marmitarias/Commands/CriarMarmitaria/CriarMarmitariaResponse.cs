namespace Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;

/// <summary>
/// Resposta do cadastro de marmitaria.
/// </summary>
/// <param name="Id">Identificador da marmitaria criada.</param>
public sealed record CriarMarmitariaResponse(Guid Id);
