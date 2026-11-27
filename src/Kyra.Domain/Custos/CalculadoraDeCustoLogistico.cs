using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Custos;

/// <summary>
/// Calcula o custo mensal de coleta e entrega a partir das rotas.
/// </summary>
/// <remarks>Especificação, seção 7.2. MVP: um veículo e um motorista.</remarks>
public static class CalculadoraDeCustoLogistico
{
    /// <summary>
    /// Calcula energia, manutenção, motorista e custo fixo do veículo para um mês típico.
    /// </summary>
    /// <param name="veiculo">Veículo das rotas.</param>
    /// <param name="motorista">Motorista; deve ter a função <see cref="FuncaoEquipe.Motorista"/>.</param>
    /// <param name="rotas">Totais médios das rotas de um dia.</param>
    /// <param name="parametros">Parâmetros do cenário.</param>
    /// <returns>Os custos logísticos do mês.</returns>
    public static ResultadoLogistica Calcular(
        Veiculo veiculo,
        MembroEquipe motorista,
        ResumoRotas rotas,
        ParametrosCenario parametros)
    {
        ArgumentNullException.ThrowIfNull(veiculo);
        ArgumentNullException.ThrowIfNull(motorista);
        ArgumentNullException.ThrowIfNull(rotas);
        ArgumentNullException.ThrowIfNull(parametros);
        if (motorista.Funcao != FuncaoEquipe.Motorista)
        {
            throw new ArgumentException("O membro da equipe informado não é motorista.", nameof(motorista));
        }

        Distancia distanciaMes = rotas.DistanciaPorDia * parametros.DiasOperacaoMes;
        Duracao duracaoMes = rotas.DuracaoPorDia * parametros.DiasOperacaoMes;
        decimal unidadesEnergia = (decimal)(distanciaMes.Quilometros / veiculo.RendimentoKmPorUnidade);

        return new ResultadoLogistica
        {
            DistanciaMes = distanciaMes,
            DuracaoMes = duracaoMes,
            CustoEnergia = veiculo.PrecoEnergiaPorUnidade * unidadesEnergia,
            CustoManutencao = veiculo.ManutencaoPorKm * (decimal)distanciaMes.Quilometros,
            CustoMotorista = CalcularCustoMotorista(motorista, duracaoMes),
            CustoVeiculoFixo = veiculo.CustoFixoMensal,
            OcupacaoMotorista = Percentual.DeFracao((decimal)(duracaoMes.Horas / motorista.HorasMes)),
        };
    }

    // RN05: motorista CLT custa o mês inteiro, mesmo ocioso; os demais custam pelas horas de rota.
    private static Dinheiro CalcularCustoMotorista(MembroEquipe motorista, Duracao duracaoMes)
    {
        return motorista.PossuiCustoMensalFixo
            ? motorista.CustoMensal
            : motorista.CustoHora * (decimal)duracaoMes.Horas;
    }
}
