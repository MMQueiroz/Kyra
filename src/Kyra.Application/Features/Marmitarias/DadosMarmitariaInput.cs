using Kyra.Domain.Cadastros;

namespace Kyra.Application.Features.Marmitarias;

/// <summary>
/// Dados editáveis de uma marmitaria, como chegam na entrada (criação e atualização).
/// </summary>
public sealed record DadosMarmitariaInput
{
    /// <summary>
    /// Obtém o nome fantasia.
    /// </summary>
    public string NomeFantasia { get; init; } = string.Empty;

    /// <summary>
    /// Obtém a razão social.
    /// </summary>
    public string RazaoSocial { get; init; } = string.Empty;

    /// <summary>
    /// Obtém o nome do contato; vazio quando não há contato.
    /// </summary>
    public string ContatoNome { get; init; } = string.Empty;

    /// <summary>
    /// Obtém o telefone do contato.
    /// </summary>
    public string ContatoTelefone { get; init; } = string.Empty;

    /// <summary>
    /// Obtém o e-mail do contato.
    /// </summary>
    public string ContatoEmail { get; init; } = string.Empty;

    /// <summary>
    /// Obtém o endereço.
    /// </summary>
    public string Endereco { get; init; } = string.Empty;

    /// <summary>
    /// Obtém a latitude, em graus; informe junto com a longitude.
    /// </summary>
    public double? Latitude { get; init; }

    /// <summary>
    /// Obtém a longitude, em graus; informe junto com a latitude.
    /// </summary>
    public double? Longitude { get; init; }

    /// <summary>
    /// Obtém o modelo de venda.
    /// </summary>
    public TipoVenda TipoVenda { get; init; }

    /// <summary>
    /// Obtém o preço médio da marmita, em R$.
    /// </summary>
    public decimal PrecoMedioMarmitaReais { get; init; }

    /// <summary>
    /// Obtém o custo da embalagem descartável atual, em R$ por unidade.
    /// </summary>
    public decimal CustoEmbalagemAtualReais { get; init; }

    /// <summary>
    /// Obtém os dias da semana em que recebe potes limpos.
    /// </summary>
    public IReadOnlyList<DayOfWeek> DiasEntregaPotes { get; init; } = [];

    /// <summary>
    /// Obtém o início da janela de recebimento; informe junto com o fim.
    /// </summary>
    public TimeOnly? JanelaRecebimentoInicio { get; init; }

    /// <summary>
    /// Obtém o fim da janela de recebimento; informe junto com o início.
    /// </summary>
    public TimeOnly? JanelaRecebimentoFim { get; init; }

    /// <summary>
    /// Obtém um valor que indica se a marmitaria está ativa.
    /// </summary>
    public bool Ativa { get; init; } = true;
}
