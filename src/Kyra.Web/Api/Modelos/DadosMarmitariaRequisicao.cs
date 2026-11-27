namespace Kyra.Web.Api.Modelos;

/// <summary>
/// Dados editáveis de uma marmitaria enviados à API (criação e PUT api/marmitarias/{id}).
/// </summary>
public sealed record DadosMarmitariaRequisicao
{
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
