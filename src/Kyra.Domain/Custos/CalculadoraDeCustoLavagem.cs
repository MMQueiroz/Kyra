using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Calcula o custo mensal de lavagem.
/// </summary>
/// <remarks>Especificação, seção 7.3.</remarks>
public static class CalculadoraDeCustoLavagem
{
    private const double LitrosPorMetroCubico = 1000d;

    /// <summary>
    /// Calcula insumos, mão de obra e equipamento da lavagem para um mês típico.
    /// </summary>
    /// <param name="marmitasPorMes">Volume mensal de marmitas (= potes lavados).</param>
    /// <param name="equipamento">Máquina de lavagem.</param>
    /// <param name="operadores">Operadores de lavagem.</param>
    /// <param name="parametros">Parâmetros do cenário (tarifas e horas disponíveis).</param>
    /// <returns>Os custos de lavagem do mês.</returns>
    public static ResultadoLavagem Calcular(
        double marmitasPorMes,
        EquipamentoLavagem equipamento,
        IReadOnlyCollection<MembroEquipe> operadores,
        ParametrosCenario parametros)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(marmitasPorMes);
        ArgumentNullException.ThrowIfNull(equipamento);
        ArgumentNullException.ThrowIfNull(operadores);
        ArgumentNullException.ThrowIfNull(parametros);

        double ciclosPorMes = marmitasPorMes / equipamento.PotesPorCiclo;

        return new ResultadoLavagem
        {
            CiclosPorMes = ciclosPorMes,
            HorasMaquinaMes = Duracao.DeHoras(ciclosPorMes / equipamento.CiclosPorHora),
            HorasMaquinaDisponiveisMes = Duracao.DeHoras(parametros.HorasLavagemPorDia * parametros.DiasOperacaoMes),
            CustoInsumos = CalcularCustoInsumosPorCiclo(equipamento, parametros) * (decimal)ciclosPorMes,
            CustoMaoDeObra = Dinheiro.Somar(operadores.Select(operador => operador.CustoMensal)),
            CustoEquipamento = equipamento.Depreciacao.CustoMensal + equipamento.ManutencaoMensal,
        };
    }

    private static Dinheiro CalcularCustoInsumosPorCiclo(EquipamentoLavagem equipamento, ParametrosCenario parametros)
    {
        decimal metrosCubicosAgua = (decimal)(equipamento.AguaPorCicloLitros / LitrosPorMetroCubico);
        Dinheiro agua = parametros.TarifaAguaPorMetroCubico * metrosCubicosAgua;
        Dinheiro energia = parametros.TarifaEnergiaPorKWh * (decimal)equipamento.EnergiaPorCicloKWh;

        return agua + energia + equipamento.ProdutosQuimicosPorCiclo;
    }
}
