using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Máquina de lavagem dos potes.
/// </summary>
/// <remarks>Especificação, seção 5.6.</remarks>
public sealed class EquipamentoLavagem
{
    private readonly string _descricao = string.Empty;
    private readonly int _potesPorCiclo;
    private readonly int _ciclosPorHora;
    private readonly double _aguaPorCicloLitros;
    private readonly double _energiaPorCicloKWh;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém a descrição (ex.: "Lava-louças de capota").
    /// </summary>
    public required string Descricao
    {
        get => _descricao;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _descricao = value;
        }
    }

    /// <summary>
    /// Obtém a quantidade de potes (com tampa) por ciclo.
    /// </summary>
    public required int PotesPorCiclo
    {
        get => _potesPorCiclo;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _potesPorCiclo = value;
        }
    }

    /// <summary>
    /// Obtém a quantidade de ciclos por hora.
    /// </summary>
    public required int CiclosPorHora
    {
        get => _ciclosPorHora;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _ciclosPorHora = value;
        }
    }

    /// <summary>
    /// Obtém o consumo de água por ciclo, em litros.
    /// </summary>
    public required double AguaPorCicloLitros
    {
        get => _aguaPorCicloLitros;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _aguaPorCicloLitros = value;
        }
    }

    /// <summary>
    /// Obtém o consumo de energia por ciclo, em kWh.
    /// </summary>
    public required double EnergiaPorCicloKWh
    {
        get => _energiaPorCicloKWh;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _energiaPorCicloKWh = value;
        }
    }

    /// <summary>
    /// Obtém o custo de detergente, secante e sanitizante por ciclo.
    /// </summary>
    public required Dinheiro ProdutosQuimicosPorCiclo { get; init; }

    /// <summary>
    /// Obtém os dados de depreciação.
    /// </summary>
    public required Depreciacao Depreciacao { get; init; }

    /// <summary>
    /// Obtém o custo de manutenção mensal.
    /// </summary>
    public Dinheiro ManutencaoMensal { get; init; }
}
