namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// Intervalo de tempo de operação, armazenado em horas. Nunca negativo.
/// </summary>
public readonly record struct Duracao
{
    private const double MinutosPorHora = 60d;

    private Duracao(double horas)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(horas);
        if (!double.IsFinite(horas))
        {
            throw new ArgumentOutOfRangeException(nameof(horas), horas, "A duração deve ser finita.");
        }

        Horas = horas;
    }

    /// <summary>
    /// Obtém o valor em horas.
    /// </summary>
    public double Horas { get; }

    /// <summary>
    /// Obtém o valor em minutos.
    /// </summary>
    public double Minutos => Horas * MinutosPorHora;

    /// <summary>
    /// Multiplica a duração por um fator não negativo.
    /// </summary>
    /// <param name="duracao">Duração.</param>
    /// <param name="fator">Fator multiplicador.</param>
    /// <returns>A duração multiplicada.</returns>
    public static Duracao operator *(Duracao duracao, double fator) => new(duracao.Horas * fator);

    /// <summary>
    /// Soma duas durações.
    /// </summary>
    /// <param name="esquerda">Primeira parcela.</param>
    /// <param name="direita">Segunda parcela.</param>
    /// <returns>A soma.</returns>
    public static Duracao operator +(Duracao esquerda, Duracao direita) => new(esquerda.Horas + direita.Horas);

    /// <summary>
    /// Cria uma duração a partir de horas.
    /// </summary>
    /// <param name="horas">Valor em horas.</param>
    /// <returns>A duração.</returns>
    public static Duracao DeHoras(double horas) => new(horas);

    /// <summary>
    /// Cria uma duração a partir de minutos.
    /// </summary>
    /// <param name="minutos">Valor em minutos.</param>
    /// <returns>A duração.</returns>
    public static Duracao DeMinutos(double minutos) => new(minutos / MinutosPorHora);

    /// <inheritdoc />
    public override string ToString() => $"{Horas:N2} h";
}
