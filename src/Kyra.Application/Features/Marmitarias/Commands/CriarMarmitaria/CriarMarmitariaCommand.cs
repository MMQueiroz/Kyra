using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;

/// <summary>
/// Cadastra uma nova marmitaria.
/// </summary>
/// <param name="Cnpj">CNPJ, com ou sem máscara.</param>
/// <param name="Dados">Dados editáveis.</param>
public sealed record CriarMarmitariaCommand(string Cnpj, DadosMarmitariaInput Dados)
    : IRequest<Result<CriarMarmitariaResponse>>;
