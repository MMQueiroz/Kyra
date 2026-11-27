using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;
using Kyra.Domain.Resultados;

namespace Kyra.Domain.Custos;

/// <summary>
/// Calcula o preço de venda a partir do custo, da margem e dos impostos.
/// </summary>
/// <remarks>Especificação, seção 7.6.</remarks>
public static class CalculadoraDePreco
{
    /// <summary>
    /// Calcula preço = custo ÷ (1 − margem − impostos).
    /// </summary>
    /// <param name="custoPorMarmita">Custo por marmita.</param>
    /// <param name="parametros">Parâmetros do cenário (margem e alíquota).</param>
    /// <returns>O preço por marmita, ou falha se margem + impostos ≥ 100%.</returns>
    public static Result<Dinheiro> CalcularPrecoMarmita(Dinheiro custoPorMarmita, ParametrosCenario parametros)
    {
        ArgumentNullException.ThrowIfNull(parametros);

        decimal fracaoDoPrecoQueCobreCusto = 1m - parametros.MargemLucro.Fracao - parametros.AliquotaImpostos.Fracao;
        if (fracaoDoPrecoQueCobreCusto <= 0m)
        {
            return Result.Failure<Dinheiro>(ErrosDoCalculoDeCusto.MargemEImpostosInviaveis);
        }

        return Result.Success(custoPorMarmita / fracaoDoPrecoQueCobreCusto);
    }
}
