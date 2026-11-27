namespace Kyra.Domain.Cadastros;

/// <summary>
/// Frequência de coleta dos potes no cliente final.
/// </summary>
public enum FrequenciaColeta
{
    /// <summary>
    /// Uma coleta por semana.
    /// </summary>
    Semanal,

    /// <summary>
    /// Duas coletas por semana.
    /// </summary>
    DuasVezesSemana,

    /// <summary>
    /// Uma coleta por dia de operação.
    /// </summary>
    Diaria,

    /// <summary>
    /// Uma coleta a cada duas semanas.
    /// </summary>
    Quinzenal,
}
