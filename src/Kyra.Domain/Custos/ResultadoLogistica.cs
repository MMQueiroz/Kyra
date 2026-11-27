using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Custos mensais de coleta e entrega.
/// </summary>
public sealed record ResultadoLogistica
{
    /// <summary>
    /// Obtém a distância percorrida no mês.
    /// </summary>
    public required Distancia DistanciaMes { get; init; }

    /// <summary>
    /// Obtém o tempo de rota no mês.
    /// </summary>
    public required Duracao DuracaoMes { get; init; }

    /// <summary>
    /// Obtém o custo de combustível ou energia elétrica.
    /// </summary>
    public required Dinheiro CustoEnergia { get; init; }

    /// <summary>
    /// Obtém o custo de manutenção do veículo.
    /// </summary>
    public required Dinheiro CustoManutencao { get; init; }

    /// <summary>
    /// Obtém o custo do motorista.
    /// </summary>
    public required Dinheiro CustoMotorista { get; init; }

    /// <summary>
    /// Obtém o custo fixo do veículo (depreciação, seguro, IPVA, licenciamento).
    /// </summary>
    public required Dinheiro CustoVeiculoFixo { get; init; }

    /// <summary>
    /// Obtém a ocupação do motorista: horas de rota ÷ horas disponíveis. Acima de 100% indica sobrecarga.
    /// </summary>
    public required Percentual OcupacaoMotorista { get; init; }

    /// <summary>
    /// Obtém o custo logístico total.
    /// </summary>
    public Dinheiro Total => CustoEnergia + CustoManutencao + CustoMotorista + CustoVeiculoFixo;
}
