using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Custos mensais por componente, antes da reserva e da precificação.
/// </summary>
/// <param name="Volume">Volume mensal e pool de potes.</param>
/// <param name="Logistica">Custos de logística.</param>
/// <param name="Lavagem">Custos de lavagem.</param>
/// <param name="Potes">Custos de potes.</param>
internal sealed record ComponentesDeCusto(
    ResultadoVolume Volume,
    ResultadoLogistica Logistica,
    ResultadoLavagem Lavagem,
    ResultadoPotes Potes)
{
    /// <summary>
    /// Obtém a soma dos custos fixos gerais.
    /// </summary>
    public required Dinheiro CustosFixos { get; init; }

    /// <summary>
    /// Obtém a soma de todos os componentes.
    /// </summary>
    public Dinheiro Total => Logistica.Total + Lavagem.Total + Potes.CustoMensal + CustosFixos;
}
