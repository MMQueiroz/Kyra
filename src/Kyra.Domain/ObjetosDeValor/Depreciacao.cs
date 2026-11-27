namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// Depreciação linear de um bem (veículo, equipamento de lavagem).
/// </summary>
public sealed record Depreciacao
{
    private const int MesesPorAno = 12;

    /// <summary>
    /// Cria uma instância de <see cref="Depreciacao"/>.
    /// </summary>
    /// <param name="valorAquisicao">Valor pago pelo bem.</param>
    /// <param name="valorResidual">Valor estimado ao fim da vida útil; não pode superar a aquisição.</param>
    /// <param name="vidaUtilAnos">Vida útil em anos; deve ser positiva.</param>
    public Depreciacao(Dinheiro valorAquisicao, Dinheiro valorResidual, int vidaUtilAnos)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vidaUtilAnos);
        if (valorResidual > valorAquisicao)
        {
            throw new ArgumentException("O valor residual não pode superar o valor de aquisição.", nameof(valorResidual));
        }

        ValorAquisicao = valorAquisicao;
        ValorResidual = valorResidual;
        VidaUtilAnos = vidaUtilAnos;
    }

    /// <summary>
    /// Obtém o valor pago pelo bem.
    /// </summary>
    public Dinheiro ValorAquisicao { get; }

    /// <summary>
    /// Obtém o valor estimado ao fim da vida útil.
    /// </summary>
    public Dinheiro ValorResidual { get; }

    /// <summary>
    /// Obtém a vida útil em anos.
    /// </summary>
    public int VidaUtilAnos { get; }

    /// <summary>
    /// Obtém a depreciação mensal: (aquisição − residual) ÷ (vida útil × 12).
    /// </summary>
    /// <remarks>Especificação, seção 7.2.</remarks>
    public Dinheiro CustoMensal =>
        Dinheiro.DeReais(ValorAquisicao.Reais - ValorResidual.Reais) / (VidaUtilAnos * MesesPorAno);
}
