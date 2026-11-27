namespace Kyra.Web.Api.Modelos;

/// <summary>
/// Linha da listagem de marmitarias (GET api/marmitarias).
/// </summary>
public sealed record MarmitariaResumo
{
    public required Guid Id { get; init; }

    public required string NomeFantasia { get; init; }

    public required string Cnpj { get; init; }

    public required string Endereco { get; init; }

    public double? Latitude { get; init; }

    public double? Longitude { get; init; }

    public required bool Ativa { get; init; }
}
