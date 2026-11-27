namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// Percentual armazenado como fração (25% = 0,25). Nunca negativo; pode passar de 100%
/// (ex.: encargos trabalhistas, ocupação acima da capacidade).
/// </summary>
public readonly record struct Percentual
{
    private const decimal Cem = 100m;

    private Percentual(decimal fracao)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(fracao);

        Fracao = fracao;
    }

    /// <summary>
    /// Obtém o valor zero.
    /// </summary>
    public static Percentual Zero => default;

    /// <summary>
    /// Obtém o valor como fração (25% = 0,25).
    /// </summary>
    public decimal Fracao { get; }

    /// <summary>
    /// Obtém o valor em pontos percentuais (25% = 25).
    /// </summary>
    public decimal Porcentagem => Fracao * Cem;

    /// <summary>
    /// Cria a partir de pontos percentuais.
    /// </summary>
    /// <param name="porcentagem">Valor em pontos percentuais (25 para 25%).</param>
    /// <returns>O percentual.</returns>
    public static Percentual DePorcentagem(decimal porcentagem) => new(porcentagem / Cem);

    /// <summary>
    /// Cria a partir de uma fração.
    /// </summary>
    /// <param name="fracao">Valor como fração (0,25 para 25%).</param>
    /// <returns>O percentual.</returns>
    public static Percentual DeFracao(decimal fracao) => new(fracao);

    /// <inheritdoc />
    public override string ToString() => $"{Porcentagem:N2}%";
}
