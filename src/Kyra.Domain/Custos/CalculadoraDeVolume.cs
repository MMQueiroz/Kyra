using Kyra.Domain.Cadastros;

namespace Kyra.Domain.Custos;

/// <summary>
/// Calcula o volume mensal e o pool de potes.
/// </summary>
/// <remarks>Especificação, seção 7.1.</remarks>
public static class CalculadoraDeVolume
{
    /// <summary>
    /// Calcula V = Σ consumo semanal × semanas por mês e Pool = Σ consumo semanal × fator de giro.
    /// </summary>
    /// <param name="clientes">Clientes finais do cenário.</param>
    /// <param name="pote">Pote usado (fornece o fator de giro).</param>
    /// <param name="parametros">Parâmetros do cenário.</param>
    /// <returns>O volume mensal e o pool, arredondado para cima.</returns>
    public static ResultadoVolume Calcular(
        IReadOnlyCollection<ClienteFinal> clientes,
        Pote pote,
        ParametrosCenario parametros)
    {
        ArgumentNullException.ThrowIfNull(clientes);
        ArgumentNullException.ThrowIfNull(pote);
        ArgumentNullException.ThrowIfNull(parametros);

        int consumoSemanal = clientes.Sum(cliente => cliente.ConsumoMedioSemanal);
        double marmitasPorMes = consumoSemanal * parametros.SemanasPorMes;
        int potesNoPool = (int)Math.Ceiling(consumoSemanal * pote.FatorGiro);

        return new ResultadoVolume(marmitasPorMes, potesNoPool);
    }
}
