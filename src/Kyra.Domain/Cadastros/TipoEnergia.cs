namespace Kyra.Domain.Cadastros;

/// <summary>
/// Fonte de energia do veículo.
/// </summary>
public enum TipoEnergia
{
    /// <summary>
    /// Gasolina (R$/L).
    /// </summary>
    Gasolina,

    /// <summary>
    /// Etanol (R$/L).
    /// </summary>
    Etanol,

    /// <summary>
    /// Diesel (R$/L).
    /// </summary>
    Diesel,

    /// <summary>
    /// Energia elétrica (R$/kWh).
    /// </summary>
    Eletrico,
}
