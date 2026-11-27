namespace Kyra.Web.Api.Modelos;

/// <summary>
/// Detalhe de uma marmitaria (GET api/marmitarias/{id}).
/// </summary>
public sealed record MarmitariaDetalhe
{
    public required Guid Id { get; init; }

    public required string Cnpj { get; init; }

    public required string NomeFantasia { get; init; }

    public required string RazaoSocial { get; init; }

    public required string ContatoNome { get; init; }

    public required string ContatoTelefone { get; init; }

    public required string ContatoEmail { get; init; }

    public required string Endereco { get; init; }

    public double? Latitude { get; init; }

    public double? Longitude { get; init; }

    public required TipoVenda TipoVenda { get; init; }

    public required decimal PrecoMedioMarmitaReais { get; init; }

    public required decimal CustoEmbalagemAtualReais { get; init; }

    public required IReadOnlyList<DayOfWeek> DiasEntregaPotes { get; init; }

    public TimeOnly? JanelaRecebimentoInicio { get; init; }

    public TimeOnly? JanelaRecebimentoFim { get; init; }

    public required bool Ativa { get; init; }
}
