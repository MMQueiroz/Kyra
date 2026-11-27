using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Custo mensal de reposição dos potes e investimento inicial no pool.
/// </summary>
public sealed record ResultadoPotes
{
    /// <summary>
    /// Obtém o custo mensal de reposição (desgaste + perdas), antes da caução.
    /// </summary>
    public required Dinheiro CustoReposicao { get; init; }

    /// <summary>
    /// Obtém o valor das perdas coberto pela caução retida dos consumidores.
    /// </summary>
    public required Dinheiro ReembolsoCaucao { get; init; }

    /// <summary>
    /// Obtém o investimento inicial na compra do pool de potes (exibido à parte, fora do custo mensal).
    /// </summary>
    public required Dinheiro InvestimentoInicial { get; init; }

    /// <summary>
    /// Obtém o custo mensal líquido: reposição − reembolso da caução.
    /// </summary>
    public Dinheiro CustoMensal => Dinheiro.DeReais(CustoReposicao.Reais - ReembolsoCaucao.Reais);
}
