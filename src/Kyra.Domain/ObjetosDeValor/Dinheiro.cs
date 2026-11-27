namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// Valor monetário em reais (R$). Nunca negativo.
/// </summary>
public readonly record struct Dinheiro : IComparable<Dinheiro>
{
    private Dinheiro(decimal reais)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(reais);

        Reais = reais;
    }

    /// <summary>
    /// Obtém o valor zero.
    /// </summary>
    public static Dinheiro Zero => default;

    /// <summary>
    /// Obtém o valor em reais.
    /// </summary>
    public decimal Reais { get; }

    /// <summary>
    /// Soma dois valores.
    /// </summary>
    /// <param name="esquerda">Primeira parcela.</param>
    /// <param name="direita">Segunda parcela.</param>
    /// <returns>A soma.</returns>
    public static Dinheiro operator +(Dinheiro esquerda, Dinheiro direita) => new(esquerda.Reais + direita.Reais);

    /// <summary>
    /// Multiplica o valor por um fator não negativo.
    /// </summary>
    /// <param name="valor">Valor monetário.</param>
    /// <param name="fator">Fator multiplicador.</param>
    /// <returns>O produto.</returns>
    public static Dinheiro operator *(Dinheiro valor, decimal fator) => new(valor.Reais * fator);

    /// <summary>
    /// Divide o valor por um divisor positivo.
    /// </summary>
    /// <param name="valor">Valor monetário.</param>
    /// <param name="divisor">Divisor; deve ser positivo.</param>
    /// <returns>O quociente.</returns>
    public static Dinheiro operator /(Dinheiro valor, decimal divisor)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(divisor);

        return new Dinheiro(valor.Reais / divisor);
    }

    /// <summary>
    /// Compara dois valores.
    /// </summary>
    /// <param name="esquerda">Primeiro valor.</param>
    /// <param name="direita">Segundo valor.</param>
    /// <returns><see langword="true"/> se o primeiro for maior.</returns>
    public static bool operator >(Dinheiro esquerda, Dinheiro direita) => esquerda.Reais > direita.Reais;

    /// <summary>
    /// Compara dois valores.
    /// </summary>
    /// <param name="esquerda">Primeiro valor.</param>
    /// <param name="direita">Segundo valor.</param>
    /// <returns><see langword="true"/> se o primeiro for menor.</returns>
    public static bool operator <(Dinheiro esquerda, Dinheiro direita) => esquerda.Reais < direita.Reais;

    /// <summary>
    /// Compara dois valores.
    /// </summary>
    /// <param name="esquerda">Primeiro valor.</param>
    /// <param name="direita">Segundo valor.</param>
    /// <returns><see langword="true"/> se o primeiro for maior ou igual.</returns>
    public static bool operator >=(Dinheiro esquerda, Dinheiro direita) => esquerda.Reais >= direita.Reais;

    /// <summary>
    /// Compara dois valores.
    /// </summary>
    /// <param name="esquerda">Primeiro valor.</param>
    /// <param name="direita">Segundo valor.</param>
    /// <returns><see langword="true"/> se o primeiro for menor ou igual.</returns>
    public static bool operator <=(Dinheiro esquerda, Dinheiro direita) => esquerda.Reais <= direita.Reais;

    /// <summary>
    /// Cria um valor monetário.
    /// </summary>
    /// <param name="reais">Valor em reais; não pode ser negativo.</param>
    /// <returns>O valor monetário.</returns>
    public static Dinheiro DeReais(decimal reais) => new(reais);

    /// <summary>
    /// Soma uma sequência de valores.
    /// </summary>
    /// <param name="valores">Valores a somar.</param>
    /// <returns>A soma; zero se a sequência for vazia.</returns>
    public static Dinheiro Somar(IEnumerable<Dinheiro> valores) => new(valores.Sum(valor => valor.Reais));

    /// <inheritdoc />
    public int CompareTo(Dinheiro other) => Reais.CompareTo(other.Reais);

    /// <inheritdoc />
    public override string ToString() => $"R$ {Reais:N2}";
}
