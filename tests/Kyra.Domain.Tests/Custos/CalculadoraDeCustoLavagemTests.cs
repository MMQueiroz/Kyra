using Kyra.Domain.Custos;

namespace Kyra.Domain.Tests.Custos;

public class CalculadoraDeCustoLavagemTests
{
    private const decimal Tolerancia = 0.0001m;

    [Fact]
    public void Calcular_CenarioDeReferencia_RetornaComponentesDaLavagem()
    {
        ResultadoLavagem resultado = CalculadoraDeCustoLavagem.Calcular(
            240d,
            CenarioDeReferencia.Equipamento(),
            [CenarioDeReferencia.OperadorLavagem()],
            CenarioDeReferencia.Parametros());

        resultado.CiclosPorMes.Should().BeApproximately(12d, 1e-9);
        resultado.HorasMaquinaMes.Horas.Should().BeApproximately(0.4d, 1e-9);
        resultado.CustoInsumos.Reais.Should().BeApproximately(12m, Tolerancia);
        resultado.CustoMaoDeObra.Reais.Should().BeApproximately(1_500m, Tolerancia);
        resultado.CustoEquipamento.Reais.Should().BeApproximately(250m, Tolerancia);
        resultado.Total.Reais.Should().BeApproximately(1_762m, Tolerancia);
    }

    [Fact]
    public void Calcular_DemandaDentroDaCapacidade_NaoExcedeCapacidade()
    {
        ResultadoLavagem resultado = CalculadoraDeCustoLavagem.Calcular(
            240d,
            CenarioDeReferencia.Equipamento(),
            [CenarioDeReferencia.OperadorLavagem()],
            CenarioDeReferencia.Parametros());

        resultado.ExcedeCapacidade.Should().BeFalse();
    }

    [Fact]
    public void Calcular_DemandaAcimaDaCapacidade_ExcedeCapacidade()
    {
        // 0,01 h/dia × 20 dias = 0,2 h disponíveis, contra 0,4 h necessárias.
        ResultadoLavagem resultado = CalculadoraDeCustoLavagem.Calcular(
            240d,
            CenarioDeReferencia.Equipamento(),
            [CenarioDeReferencia.OperadorLavagem()],
            CenarioDeReferencia.Parametros(horasLavagemPorDia: 0.01));

        resultado.ExcedeCapacidade.Should().BeTrue();
    }
}
