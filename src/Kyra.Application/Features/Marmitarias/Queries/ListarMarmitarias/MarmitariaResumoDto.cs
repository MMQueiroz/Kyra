namespace Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;

/// <summary>
/// Linha da listagem de marmitarias, com o necessário para exibir a tabela e o mapa.
/// </summary>
public sealed record MarmitariaResumoDto
{
    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Obtém o nome fantasia.
    /// </summary>
    public required string NomeFantasia { get; init; }

    /// <summary>
    /// Obtém o CNPJ com máscara.
    /// </summary>
    public required string Cnpj { get; init; }

    /// <summary>
    /// Obtém o endereço.
    /// </summary>
    public required string Endereco { get; init; }

    /// <summary>
    /// Obtém a latitude, em graus, se geocodificada.
    /// </summary>
    public double? Latitude { get; init; }

    /// <summary>
    /// Obtém a longitude, em graus, se geocodificada.
    /// </summary>
    public double? Longitude { get; init; }

    /// <summary>
    /// Obtém um valor que indica se está ativa.
    /// </summary>
    public required bool Ativa { get; init; }
}
