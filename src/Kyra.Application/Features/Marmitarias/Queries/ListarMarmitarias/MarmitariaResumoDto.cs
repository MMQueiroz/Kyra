namespace Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;

/// <summary>
/// Linha da listagem de marmitarias.
/// </summary>
/// <param name="Id">Identificador.</param>
/// <param name="NomeFantasia">Nome fantasia.</param>
/// <param name="Cnpj">CNPJ com máscara.</param>
/// <param name="Ativa">Indica se está ativa.</param>
public sealed record MarmitariaResumoDto(Guid Id, string NomeFantasia, string Cnpj, bool Ativa);
