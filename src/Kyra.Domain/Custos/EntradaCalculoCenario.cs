using Kyra.Domain.Cadastros;

namespace Kyra.Domain.Custos;

/// <summary>
/// Dados de um cenário necessários para calcular o custo por marmita.
/// </summary>
public sealed record EntradaCalculoCenario
{
    /// <summary>
    /// Obtém os clientes finais incluídos no cenário.
    /// </summary>
    public required IReadOnlyCollection<ClienteFinal> Clientes { get; init; }

    /// <summary>
    /// Obtém o veículo das rotas.
    /// </summary>
    public required Veiculo Veiculo { get; init; }

    /// <summary>
    /// Obtém o motorista.
    /// </summary>
    public required MembroEquipe Motorista { get; init; }

    /// <summary>
    /// Obtém os operadores de lavagem.
    /// </summary>
    public required IReadOnlyCollection<MembroEquipe> OperadoresLavagem { get; init; }

    /// <summary>
    /// Obtém a máquina de lavagem.
    /// </summary>
    public required EquipamentoLavagem EquipamentoLavagem { get; init; }

    /// <summary>
    /// Obtém o pote usado.
    /// </summary>
    public required Pote Pote { get; init; }

    /// <summary>
    /// Obtém os custos fixos gerais.
    /// </summary>
    public required IReadOnlyCollection<CustoFixo> CustosFixos { get; init; }

    /// <summary>
    /// Obtém os totais médios das rotas de um dia.
    /// </summary>
    public required ResumoRotas Rotas { get; init; }

    /// <summary>
    /// Obtém os parâmetros do cenário.
    /// </summary>
    public required ParametrosCenario Parametros { get; init; }
}
