using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Dados editáveis de uma marmitaria (tudo exceto identificador e CNPJ), já validados.
/// </summary>
/// <remarks>Especificação, seção 5.2.</remarks>
public sealed record DadosMarmitaria
{
    private readonly string _nomeFantasia = string.Empty;
    private readonly string _endereco = string.Empty;
    private readonly IReadOnlySet<DayOfWeek> _diasEntregaPotes = new HashSet<DayOfWeek>();

    /// <summary>
    /// Obtém o nome fantasia.
    /// </summary>
    public required string NomeFantasia
    {
        get => _nomeFantasia;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _nomeFantasia = value.Trim();
        }
    }

    /// <summary>
    /// Obtém a razão social.
    /// </summary>
    public string RazaoSocial { get; init; } = string.Empty;

    /// <summary>
    /// Obtém o contato, se informado.
    /// </summary>
    public Contato? Contato { get; init; }

    /// <summary>
    /// Obtém o endereço.
    /// </summary>
    public required string Endereco
    {
        get => _endereco;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _endereco = value.Trim();
        }
    }

    /// <summary>
    /// Obtém a localização geocodificada, ou <see langword="null"/> se ainda não geocodificada.
    /// </summary>
    public Coordenada? Localizacao { get; init; }

    /// <summary>
    /// Obtém o modelo de venda.
    /// </summary>
    public required TipoVenda TipoVenda { get; init; }

    /// <summary>
    /// Obtém o preço médio da marmita, usado para calcular o peso da embalagem no preço.
    /// </summary>
    public required Dinheiro PrecoMedioMarmita { get; init; }

    /// <summary>
    /// Obtém o custo por unidade da embalagem descartável usada hoje.
    /// </summary>
    public required Dinheiro CustoEmbalagemAtual { get; init; }

    /// <summary>
    /// Obtém os dias da semana em que recebe potes limpos; ao menos um.
    /// </summary>
    public required IReadOnlySet<DayOfWeek> DiasEntregaPotes
    {
        get => _diasEntregaPotes;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value.Count == 0)
            {
                throw new ArgumentException("Informe ao menos um dia de entrega de potes.", nameof(value));
            }

            _diasEntregaPotes = value;
        }
    }

    /// <summary>
    /// Obtém a janela de recebimento, se houver.
    /// </summary>
    public JanelaHorario? JanelaRecebimento { get; init; }

    /// <summary>
    /// Obtém um valor que indica se a marmitaria está ativa.
    /// </summary>
    public bool Ativa { get; init; } = true;
}
