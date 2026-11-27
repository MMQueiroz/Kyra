using Kyra.Domain.Custos;
using Kyra.Domain.Resultados;

namespace Kyra.Domain.Tests.Custos;

public class CalculadoraDeCustoDoCenarioTests
{
    private const decimal Tolerancia = 0.0001m;

    [Fact]
    public void Calcular_CenarioDeReferencia_RetornaCustoTotalEPorMarmita()
    {
        ResultadoCalculoCenario resultado = CalculadoraDeCustoDoCenario.Calcular(CenarioDeReferencia.Entrada()).Value;

        resultado.CustosFixos.Reais.Should().BeApproximately(1_238m, Tolerancia);
        resultado.ReservaImprevistos.Reais.Should().BeApproximately(384.40m, Tolerancia);
        resultado.CustoTotal.Reais.Should().BeApproximately(8_072.40m, Tolerancia);
        resultado.CustoPorMarmita.Reais.Should().BeApproximately(33.635m, Tolerancia);
    }

    [Fact]
    public void Calcular_CenarioDeReferencia_RetornaPrecoLucroEPayback()
    {
        ResultadoCalculoCenario resultado = CalculadoraDeCustoDoCenario.Calcular(CenarioDeReferencia.Entrada()).Value;

        resultado.PrecoPorMarmita.Reais.Should().BeApproximately(33.635m / 0.69m, Tolerancia);
        resultado.LucroMensal.Reais.Should().BeApproximately(33.635m / 0.69m * 240m * 0.25m, Tolerancia);
        resultado.PaybackMeses.Should().BeApproximately(1_500d / (33.635d / 0.69d * 240d * 0.25d), 1e-6);
    }

    [Fact]
    public void Calcular_CenarioDeReferencia_NaoGeraAlertas()
    {
        ResultadoCalculoCenario resultado = CalculadoraDeCustoDoCenario.Calcular(CenarioDeReferencia.Entrada()).Value;

        resultado.Alertas.Should().BeEmpty();
    }

    [Fact]
    public void Calcular_SemClientes_RetornaFalhaDeCenarioSemConsumo()
    {
        EntradaCalculoCenario entrada = CenarioDeReferencia.Entrada() with { Clientes = [] };

        Result<ResultadoCalculoCenario> resultado = CalculadoraDeCustoDoCenario.Calcular(entrada);

        resultado.Error.Should().Be(ErrosDoCalculoDeCusto.CenarioSemConsumo);
    }

    [Fact]
    public void Calcular_RotasAcimaDasHorasDoMotorista_GeraAlertaDeMotorista()
    {
        // 10 h/dia × 20 dias = 200 h, contra 176 h disponíveis.
        EntradaCalculoCenario entrada = CenarioDeReferencia.Entrada() with { Rotas = CenarioDeReferencia.Rotas(horasPorDia: 10) };

        ResultadoCalculoCenario resultado = CalculadoraDeCustoDoCenario.Calcular(entrada).Value;

        resultado.Alertas.Should().ContainSingle(alerta => alerta.Tipo == TipoAlerta.MotoristaAcimaDaCapacidade);
    }

    [Fact]
    public void Calcular_LavagemAcimaDaCapacidade_GeraAlertaDeLavagem()
    {
        EntradaCalculoCenario entrada = CenarioDeReferencia.Entrada() with
        {
            Parametros = CenarioDeReferencia.Parametros(horasLavagemPorDia: 0.01),
        };

        ResultadoCalculoCenario resultado = CalculadoraDeCustoDoCenario.Calcular(entrada).Value;

        resultado.Alertas.Should().ContainSingle(alerta => alerta.Tipo == TipoAlerta.LavagemAcimaDaCapacidade);
    }

    [Fact]
    public void Calcular_ClienteSemLocalizacao_GeraAlertaDeRoteirizacao()
    {
        EntradaCalculoCenario entrada = CenarioDeReferencia.Entrada() with
        {
            Clientes = [CenarioDeReferencia.Cliente(10, null)],
        };

        ResultadoCalculoCenario resultado = CalculadoraDeCustoDoCenario.Calcular(entrada).Value;

        resultado.Alertas.Should().ContainSingle(alerta => alerta.Tipo == TipoAlerta.ClientesSemLocalizacao);
    }
}
