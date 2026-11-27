using Kyra.Domain.ObjetosDeValor;
using Kyra.Domain.Resultados;

namespace Kyra.Domain.Custos;

/// <summary>
/// Calcula o custo real por marmita e o preço sugerido de um cenário.
/// </summary>
/// <remarks>Especificação, seção 7.</remarks>
public static class CalculadoraDeCustoDoCenario
{
    /// <summary>
    /// Executa o cálculo completo de um mês típico.
    /// </summary>
    /// <param name="entrada">Dados do cenário.</param>
    /// <returns>O resultado, ou falha se não há consumo ou se margem + impostos ≥ 100%.</returns>
    public static Result<ResultadoCalculoCenario> Calcular(EntradaCalculoCenario entrada)
    {
        ArgumentNullException.ThrowIfNull(entrada);

        ResultadoVolume volume = CalculadoraDeVolume.Calcular(entrada.Clientes, entrada.Pote, entrada.Parametros);
        if (volume.MarmitasPorMes <= 0d)
        {
            return Result.Failure<ResultadoCalculoCenario>(ErrosDoCalculoDeCusto.CenarioSemConsumo);
        }

        return Precificar(entrada, CalcularComponentes(entrada, volume));
    }

    private static ComponentesDeCusto CalcularComponentes(EntradaCalculoCenario entrada, ResultadoVolume volume)
    {
        return new ComponentesDeCusto(
            volume,
            CalculadoraDeCustoLogistico.Calcular(entrada.Veiculo, entrada.Motorista, entrada.Rotas, entrada.Parametros),
            CalculadoraDeCustoLavagem.Calcular(
                volume.MarmitasPorMes, entrada.EquipamentoLavagem, entrada.OperadoresLavagem, entrada.Parametros),
            CalculadoraDeCustoPotes.Calcular(volume.MarmitasPorMes, volume.PotesNoPool, entrada.Pote))
        {
            CustosFixos = Dinheiro.Somar(entrada.CustosFixos.Select(custo => custo.ValorMensal)),
        };
    }

    private static Result<ResultadoCalculoCenario> Precificar(EntradaCalculoCenario entrada, ComponentesDeCusto componentes)
    {
        decimal marmitasPorMes = (decimal)componentes.Volume.MarmitasPorMes;
        Dinheiro reserva = componentes.Total * entrada.Parametros.ReservaImprevistos.Fracao;
        Dinheiro custoTotal = componentes.Total + reserva;
        Dinheiro custoPorMarmita = custoTotal / marmitasPorMes;

        Result<Dinheiro> preco = CalculadoraDePreco.CalcularPrecoMarmita(custoPorMarmita, entrada.Parametros);
        if (!preco.IsSuccess)
        {
            return Result.Failure<ResultadoCalculoCenario>(preco.Error!);
        }

        Dinheiro lucroMensal = preco.Value * marmitasPorMes * entrada.Parametros.MargemLucro.Fracao;

        return Result.Success(new ResultadoCalculoCenario
        {
            Volume = componentes.Volume,
            Logistica = componentes.Logistica,
            Lavagem = componentes.Lavagem,
            Potes = componentes.Potes,
            CustosFixos = componentes.CustosFixos,
            ReservaImprevistos = reserva,
            CustoTotal = custoTotal,
            CustoPorMarmita = custoPorMarmita,
            PrecoPorMarmita = preco.Value,
            LucroMensal = lucroMensal,
            PaybackMeses = CalcularPaybackMeses(componentes.Potes.InvestimentoInicial, lucroMensal),
            Alertas = GerarAlertas(entrada.Clientes.Count(cliente => !cliente.PossuiLocalizacao), componentes),
        });
    }

    private static double? CalcularPaybackMeses(Dinheiro investimento, Dinheiro lucroMensal)
    {
        return lucroMensal > Dinheiro.Zero ? (double)(investimento.Reais / lucroMensal.Reais) : null;
    }

    private static List<Alerta> GerarAlertas(int clientesSemLocalizacao, ComponentesDeCusto componentes)
    {
        List<Alerta> alertas = [];
        if (componentes.Logistica.OcupacaoMotorista.Fracao > 1m)
        {
            alertas.Add(new Alerta(
                TipoAlerta.MotoristaAcimaDaCapacidade,
                $"As rotas ocupam {componentes.Logistica.OcupacaoMotorista} das horas disponíveis do motorista."));
        }

        if (componentes.Lavagem.ExcedeCapacidade)
        {
            alertas.Add(new Alerta(
                TipoAlerta.LavagemAcimaDaCapacidade,
                $"A lavagem precisa de {componentes.Lavagem.HorasMaquinaMes} de máquina; há {componentes.Lavagem.HorasMaquinaDisponiveisMes} disponíveis."));
        }

        if (clientesSemLocalizacao > 0)
        {
            alertas.Add(new Alerta(
                TipoAlerta.ClientesSemLocalizacao,
                $"{clientesSemLocalizacao} cliente(s) sem localização ficam fora da roteirização."));
        }

        return alertas;
    }
}
