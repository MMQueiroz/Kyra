using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Parâmetros gerais de um cenário de orçamento.
/// Os valores iniciais são os padrões sugeridos na especificação.
/// </summary>
/// <remarks>Especificação, seção 5.9.</remarks>
public sealed class ParametrosCenario
{
    private const double SemanasPorMesPadrao = 4.33;
    private const int DiasOperacaoSemanaPadrao = 5;
    private const int DiasPorSemana = 7;
    private const double TempoParadaPortariaMinutosPadrao = 3;
    private const double TempoParadaPortaMinutosPadrao = 5;
    private const double TempoCarregamentoBaseMinutosPadrao = 15;
    private const decimal MargemLucroPorcentagemPadrao = 25;
    private const decimal ReservaImprevistosPorcentagemPadrao = 5;
    private const double FatorTrafegoPadrao = 1.2;
    private const int LimitePotesBaixaEficienciaPadrao = 5;

    private readonly double _semanasPorMes = SemanasPorMesPadrao;
    private readonly int _diasOperacaoSemana = DiasOperacaoSemanaPadrao;
    private readonly double _fatorTrafego = FatorTrafegoPadrao;
    private readonly double _horasLavagemPorDia;
    private readonly int _limitePotesBaixaEficiencia = LimitePotesBaixaEficienciaPadrao;

    /// <summary>
    /// Obtém a quantidade de semanas em um mês típico.
    /// </summary>
    public double SemanasPorMes
    {
        get => _semanasPorMes;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _semanasPorMes = value;
        }
    }

    /// <summary>
    /// Obtém a quantidade de dias de operação por semana (1 a 7).
    /// </summary>
    public int DiasOperacaoSemana
    {
        get => _diasOperacaoSemana;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, DiasPorSemana);
            _diasOperacaoSemana = value;
        }
    }

    /// <summary>
    /// Obtém o tempo de parada padrão quando os potes ficam na portaria.
    /// </summary>
    public Duracao TempoParadaPortaria { get; init; } = Duracao.DeMinutos(TempoParadaPortariaMinutosPadrao);

    /// <summary>
    /// Obtém o tempo de parada padrão quando a coleta é na porta.
    /// </summary>
    public Duracao TempoParadaPorta { get; init; } = Duracao.DeMinutos(TempoParadaPortaMinutosPadrao);

    /// <summary>
    /// Obtém o tempo de carregamento na base, por viagem.
    /// </summary>
    public Duracao TempoCarregamentoBase { get; init; } = Duracao.DeMinutos(TempoCarregamentoBaseMinutosPadrao);

    /// <summary>
    /// Obtém a margem de lucro sobre o preço.
    /// </summary>
    public Percentual MargemLucro { get; init; } = Percentual.DePorcentagem(MargemLucroPorcentagemPadrao);

    /// <summary>
    /// Obtém a alíquota de impostos sobre o preço (conforme o regime tributário).
    /// </summary>
    public required Percentual AliquotaImpostos { get; init; }

    /// <summary>
    /// Obtém a reserva para imprevistos, aplicada sobre o custo.
    /// </summary>
    public Percentual ReservaImprevistos { get; init; } = Percentual.DePorcentagem(ReservaImprevistosPorcentagemPadrao);

    /// <summary>
    /// Obtém o fator que multiplica os tempos de deslocamento calculados por velocidade média.
    /// </summary>
    public double FatorTrafego
    {
        get => _fatorTrafego;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1d);
            _fatorTrafego = value;
        }
    }

    /// <summary>
    /// Obtém a tarifa de água, em R$ por m³.
    /// </summary>
    public required Dinheiro TarifaAguaPorMetroCubico { get; init; }

    /// <summary>
    /// Obtém a tarifa de energia elétrica da base, em R$ por kWh.
    /// </summary>
    public required Dinheiro TarifaEnergiaPorKWh { get; init; }

    /// <summary>
    /// Obtém as horas disponíveis de máquina de lavagem por dia de operação.
    /// </summary>
    public required double HorasLavagemPorDia
    {
        get => _horasLavagemPorDia;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _horasLavagemPorDia = value;
        }
    }

    /// <summary>
    /// Obtém o mínimo de potes por coleta abaixo do qual o cliente é "baixa eficiência" (RN04).
    /// </summary>
    public int LimitePotesBaixaEficiencia
    {
        get => _limitePotesBaixaEficiencia;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _limitePotesBaixaEficiencia = value;
        }
    }

    /// <summary>
    /// Obtém a quantidade de dias de operação em um mês típico.
    /// </summary>
    public double DiasOperacaoMes => DiasOperacaoSemana * SemanasPorMes;
}
