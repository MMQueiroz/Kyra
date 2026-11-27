using Kyra.Domain.Resultados;

namespace Kyra.Domain.Custos;

/// <summary>
/// Falhas de negócio esperadas no cálculo de custo de um cenário.
/// </summary>
public static class ErrosDoCalculoDeCusto
{
    /// <summary>
    /// Obtém a falha de cenário sem consumo: não há marmitas para dividir o custo.
    /// </summary>
    public static Error CenarioSemConsumo { get; } =
        new(TipoErro.Validacao, "Cenario.SemConsumo", "O cenário não tem consumo de marmitas; não é possível calcular o custo por marmita.");

    /// <summary>
    /// Obtém a falha de margem de lucro somada aos impostos igual ou acima de 100% do preço.
    /// </summary>
    public static Error MargemEImpostosInviaveis { get; } =
        new(TipoErro.Validacao, "Cenario.MargemEImpostosInviaveis", "A margem de lucro somada à alíquota de impostos deve ser menor que 100%.");
}
