using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Quem compra a marmita da marmitaria; é o ponto de coleta dos potes.
/// </summary>
/// <remarks>
/// Especificação, seção 5.3. Dado pessoal (LGPD, RN07): o identificador pode ser anonimizado.
/// </remarks>
public sealed class ClienteFinal
{
    private readonly string _identificador = string.Empty;
    private readonly string _endereco = string.Empty;
    private readonly int _consumoMedioSemanal;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém a marmitaria de quem o cliente compra.
    /// </summary>
    public required Guid MarmitariaId { get; init; }

    /// <summary>
    /// Obtém o nome ou um identificador anonimizado.
    /// </summary>
    public required string Identificador
    {
        get => _identificador;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _identificador = value;
        }
    }

    /// <summary>
    /// Obtém o tipo de cliente.
    /// </summary>
    public required TipoClienteFinal Tipo { get; init; }

    /// <summary>
    /// Obtém o endereço de coleta.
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
    /// Obtém a localização geocodificada, ou <see langword="null"/> se o endereço não foi encontrado.
    /// </summary>
    public Coordenada? Localizacao { get; init; }

    /// <summary>
    /// Obtém o consumo médio, em marmitas por semana.
    /// </summary>
    public required int ConsumoMedioSemanal
    {
        get => _consumoMedioSemanal;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _consumoMedioSemanal = value;
        }
    }

    /// <summary>
    /// Obtém a frequência de coleta.
    /// </summary>
    public required FrequenciaColeta FrequenciaColeta { get; init; }

    /// <summary>
    /// Obtém os dias preferidos para coleta.
    /// </summary>
    public required IReadOnlySet<DayOfWeek> DiasPreferidosColeta { get; init; }

    /// <summary>
    /// Obtém a janela de coleta, se houver.
    /// </summary>
    public JanelaHorario? JanelaColeta { get; init; }

    /// <summary>
    /// Obtém um valor que indica se os potes são deixados na portaria (parada mais curta).
    /// </summary>
    public bool DeixaNaPortaria { get; init; }

    /// <summary>
    /// Obtém o tempo de parada específico do cliente; quando nulo, vale o padrão do cenário.
    /// </summary>
    public Duracao? TempoParada { get; init; }

    /// <summary>
    /// Obtém um valor que indica se o cliente pode entrar na roteirização (RN01).
    /// </summary>
    public bool PossuiLocalizacao => Localizacao.HasValue;
}
