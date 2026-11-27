using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Custos mensais da lavagem dos potes.
/// </summary>
public sealed record ResultadoLavagem
{
    /// <summary>
    /// Obtém a quantidade de ciclos de máquina no mês.
    /// </summary>
    public required double CiclosPorMes { get; init; }

    /// <summary>
    /// Obtém as horas de máquina necessárias no mês.
    /// </summary>
    public required Duracao HorasMaquinaMes { get; init; }

    /// <summary>
    /// Obtém as horas de máquina disponíveis no mês.
    /// </summary>
    public required Duracao HorasMaquinaDisponiveisMes { get; init; }

    /// <summary>
    /// Obtém o custo de água, energia e produtos químicos.
    /// </summary>
    public required Dinheiro CustoInsumos { get; init; }

    /// <summary>
    /// Obtém o custo mensal dos operadores de lavagem.
    /// </summary>
    public required Dinheiro CustoMaoDeObra { get; init; }

    /// <summary>
    /// Obtém o custo do equipamento (depreciação + manutenção).
    /// </summary>
    public required Dinheiro CustoEquipamento { get; init; }

    /// <summary>
    /// Obtém um valor que indica se a demanda supera a capacidade da máquina.
    /// </summary>
    public bool ExcedeCapacidade => HorasMaquinaMes.Horas > HorasMaquinaDisponiveisMes.Horas;

    /// <summary>
    /// Obtém o custo total de lavagem.
    /// </summary>
    public Dinheiro Total => CustoInsumos + CustoMaoDeObra + CustoEquipamento;
}
