using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Calcula o custo mensal dos potes e o investimento inicial no pool.
/// </summary>
/// <remarks>Especificação, seção 7.4.</remarks>
public static class CalculadoraDeCustoPotes
{
    /// <summary>
    /// Calcula C_potes = V × preço ÷ ciclos efetivos, descontando a caução das perdas quando houver.
    /// </summary>
    /// <param name="marmitasPorMes">Volume mensal de marmitas (= usos de pote).</param>
    /// <param name="potesNoPool">Tamanho do pool de potes.</param>
    /// <param name="pote">Pote usado.</param>
    /// <returns>Os custos de potes do mês e o investimento inicial.</returns>
    public static ResultadoPotes Calcular(double marmitasPorMes, int potesNoPool, Pote pote)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(marmitasPorMes);
        ArgumentOutOfRangeException.ThrowIfNegative(potesNoPool);
        ArgumentNullException.ThrowIfNull(pote);

        return new ResultadoPotes
        {
            CustoReposicao = pote.PrecoUnitario * (decimal)(marmitasPorMes / pote.CiclosEfetivos),
            ReembolsoCaucao = CalcularReembolsoCaucao(marmitasPorMes, pote),
            InvestimentoInicial = pote.PrecoUnitario * potesNoPool,
        };
    }

    // Cada pote perdido retém a caução do consumidor. O reembolso é limitado ao preço do pote:
    // a caução cobre a perda, mas não gera receita no custo.
    private static Dinheiro CalcularReembolsoCaucao(double marmitasPorMes, Pote pote)
    {
        if (pote.ValorCaucao is not { } caucao)
        {
            return Dinheiro.Zero;
        }

        Dinheiro reembolsoPorPotePerdido = caucao < pote.PrecoUnitario ? caucao : pote.PrecoUnitario;
        decimal potesPerdidosPorMes = (decimal)marmitasPorMes * pote.TaxaPerdaPorCiclo.Fracao;

        return reembolsoPorPotePerdido * potesPerdidosPorMes;
    }
}
