using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Embalagem retornável (pote + tampa).
/// </summary>
/// <remarks>Especificação, seção 5.7.</remarks>
public sealed class Pote
{
    private readonly string _descricao = string.Empty;
    private readonly int _vidaUtilCiclos;
    private readonly Percentual _taxaPerdaPorCiclo;
    private readonly double _fatorGiro;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém a descrição (ex.: "PP 750 ml com tampa").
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
    /// Obtém o preço por unidade.
    /// </summary>
    public required Dinheiro PrecoUnitario { get; init; }

    /// <summary>
    /// Obtém a vida útil, em ciclos de uso.
    /// </summary>
    public required int VidaUtilCiclos
    {
        get => _vidaUtilCiclos;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _vidaUtilCiclos = value;
        }
    }

    /// <summary>
    /// Obtém a fração de potes que não volta ou é descartada por dano, a cada ciclo.
    /// </summary>
    public required Percentual TaxaPerdaPorCiclo
    {
        get => _taxaPerdaPorCiclo;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Fracao, 1m);
            _taxaPerdaPorCiclo = value;
        }
    }

    /// <summary>
    /// Obtém o valor da caução cobrada do consumidor por pote, ou <see langword="null"/> se não há caução.
    /// </summary>
    public Dinheiro? ValorCaucao { get; init; }

    /// <summary>
    /// Obtém o fator de giro: pool de potes ÷ consumo semanal (típico: 2,0 a 3,0).
    /// </summary>
    public required double FatorGiro
    {
        get => _fatorGiro;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _fatorGiro = value;
        }
    }

    /// <summary>
    /// Obtém o número médio de usos de um pote antes de ser reposto:
    /// 1 ÷ (taxa de perda + 1 ÷ vida útil).
    /// </summary>
    /// <remarks>Especificação, seção 7.4.</remarks>
    public double CiclosEfetivos => 1d / ((double)TaxaPerdaPorCiclo.Fracao + (1d / VidaUtilCiclos));
}
