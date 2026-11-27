using Kyra.Domain.Cadastros;

namespace Kyra.Application.Features.Marmitarias.Queries.ObterMarmitariaPorId;

/// <summary>
/// Detalhe de uma marmitaria.
/// </summary>
public sealed record MarmitariaDto
{
    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Obtém o CNPJ com máscara.
    /// </summary>
    public required string Cnpj { get; init; }

    /// <summary>
    /// Obtém o nome fantasia.
    /// </summary>
    public required string NomeFantasia { get; init; }

    /// <summary>
    /// Obtém a razão social.
    /// </summary>
    public required string RazaoSocial { get; init; }

    /// <summary>
    /// Obtém o nome do contato; vazio quando não há contato.
    /// </summary>
    public required string ContatoNome { get; init; }

    /// <summary>
    /// Obtém o telefone do contato.
    /// </summary>
    public required string ContatoTelefone { get; init; }

    /// <summary>
    /// Obtém o e-mail do contato.
    /// </summary>
    public required string ContatoEmail { get; init; }

    /// <summary>
    /// Obtém o endereço.
    /// </summary>
    public required string Endereco { get; init; }

    /// <summary>
    /// Obtém a latitude, em graus.
    /// </summary>
    public double? Latitude { get; init; }

    /// <summary>
    /// Obtém a longitude, em graus.
    /// </summary>
    public double? Longitude { get; init; }

    /// <summary>
    /// Obtém o modelo de venda.
    /// </summary>
    public required TipoVenda TipoVenda { get; init; }

    /// <summary>
    /// Obtém o preço médio da marmita, em R$.
    /// </summary>
    public required decimal PrecoMedioMarmitaReais { get; init; }

    /// <summary>
    /// Obtém o custo da embalagem descartável atual, em R$ por unidade.
    /// </summary>
    public required decimal CustoEmbalagemAtualReais { get; init; }

    /// <summary>
    /// Obtém os dias da semana em que recebe potes limpos.
    /// </summary>
    public required IReadOnlyList<DayOfWeek> DiasEntregaPotes { get; init; }

    /// <summary>
    /// Obtém o início da janela de recebimento.
    /// </summary>
    public TimeOnly? JanelaRecebimentoInicio { get; init; }

    /// <summary>
    /// Obtém o fim da janela de recebimento.
    /// </summary>
    public TimeOnly? JanelaRecebimentoFim { get; init; }

    /// <summary>
    /// Obtém um valor que indica se a marmitaria está ativa.
    /// </summary>
    public required bool Ativa { get; init; }
}
