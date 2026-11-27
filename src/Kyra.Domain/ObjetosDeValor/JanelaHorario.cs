namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// Intervalo de horário dentro de um mesmo dia (ex.: janela de coleta ou de recebimento).
/// </summary>
public sealed record JanelaHorario
{
    /// <summary>
    /// Cria uma instância de <see cref="JanelaHorario"/>.
    /// </summary>
    /// <param name="inicio">Horário de início.</param>
    /// <param name="fim">Horário de fim; deve ser posterior ao início.</param>
    public JanelaHorario(TimeOnly inicio, TimeOnly fim)
    {
        if (fim <= inicio)
        {
            throw new ArgumentException("O fim da janela deve ser posterior ao início.", nameof(fim));
        }

        Inicio = inicio;
        Fim = fim;
    }

    /// <summary>
    /// Obtém o horário de início.
    /// </summary>
    public TimeOnly Inicio { get; }

    /// <summary>
    /// Obtém o horário de fim.
    /// </summary>
    public TimeOnly Fim { get; }
}
