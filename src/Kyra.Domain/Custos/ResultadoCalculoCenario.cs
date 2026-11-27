using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Resultado do cálculo de custo de um cenário, para um mês típico.
/// </summary>
public sealed record ResultadoCalculoCenario
{
    /// <summary>
    /// Obtém o volume mensal e o pool de potes.
    /// </summary>
    public required ResultadoVolume Volume { get; init; }

    /// <summary>
    /// Obtém os custos de logística.
    /// </summary>
    public required ResultadoLogistica Logistica { get; init; }

    /// <summary>
    /// Obtém os custos de lavagem.
    /// </summary>
    public required ResultadoLavagem Lavagem { get; init; }

    /// <summary>
    /// Obtém os custos de potes.
    /// </summary>
    public required ResultadoPotes Potes { get; init; }

    /// <summary>
    /// Obtém a soma dos custos fixos gerais.
    /// </summary>
    public required Dinheiro CustosFixos { get; init; }

    /// <summary>
    /// Obtém o valor da reserva para imprevistos.
    /// </summary>
    public required Dinheiro ReservaImprevistos { get; init; }

    /// <summary>
    /// Obtém o custo total mensal, já com a reserva.
    /// </summary>
    public required Dinheiro CustoTotal { get; init; }

    /// <summary>
    /// Obtém o custo por marmita.
    /// </summary>
    public required Dinheiro CustoPorMarmita { get; init; }

    /// <summary>
    /// Obtém o preço sugerido por marmita (com margem e impostos).
    /// </summary>
    public required Dinheiro PrecoPorMarmita { get; init; }

    /// <summary>
    /// Obtém o lucro mensal: preço × volume × margem.
    /// </summary>
    public required Dinheiro LucroMensal { get; init; }

    /// <summary>
    /// Obtém o prazo, em meses, para o lucro pagar o investimento inicial nos potes;
    /// <see langword="null"/> quando não há lucro.
    /// </summary>
    public required double? PaybackMeses { get; init; }

    /// <summary>
    /// Obtém os alertas para o usuário revisar.
    /// </summary>
    public required IReadOnlyList<Alerta> Alertas { get; init; }
}
