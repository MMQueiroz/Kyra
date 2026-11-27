using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Cliente B2B do serviço: recebe potes limpos e vende as marmitas.
/// </summary>
/// <remarks>Especificação, seção 5.2.</remarks>
public sealed class Marmitaria
{
    private readonly string _nomeFantasia = string.Empty;
    private readonly string _cnpj = string.Empty;
    private readonly string _endereco = string.Empty;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém o nome fantasia.
    /// </summary>
    public required string NomeFantasia
    {
        get => _nomeFantasia;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _nomeFantasia = value;
        }
    }

    /// <summary>
    /// Obtém a razão social.
    /// </summary>
    public string RazaoSocial { get; init; } = string.Empty;

    /// <summary>
    /// Obtém o CNPJ.
    /// </summary>
    public required string Cnpj
    {
        get => _cnpj;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _cnpj = value;
        }
    }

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
            _endereco = value;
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
    /// Obtém os dias da semana em que recebe potes limpos.
    /// </summary>
    public required IReadOnlySet<DayOfWeek> DiasEntregaPotes { get; init; }

    /// <summary>
    /// Obtém a janela de recebimento, se houver.
    /// </summary>
    public JanelaHorario? JanelaRecebimento { get; init; }

    /// <summary>
    /// Obtém um valor que indica se a marmitaria está ativa.
    /// </summary>
    public bool Ativa { get; init; } = true;
}
