using Kyra.Domain.Custos;

namespace Kyra.Domain.Tests.Custos;

public class CalculadoraDeVolumeTests
{
    [Fact]
    public void Calcular_CenarioDeReferencia_RetornaVolumeMensalEPool()
    {
        ResultadoVolume resultado = CalculadoraDeVolume.Calcular(
            CenarioDeReferencia.Clientes(), CenarioDeReferencia.Pote(), CenarioDeReferencia.Parametros());

        resultado.MarmitasPorMes.Should().BeApproximately(240d, 1e-9);
        resultado.PotesNoPool.Should().Be(150);
    }

    [Fact]
    public void Calcular_PoolFracionario_ArredondaParaCima()
    {
        ResultadoVolume resultado = CalculadoraDeVolume.Calcular(
            [CenarioDeReferencia.Cliente(7, null)], CenarioDeReferencia.Pote(), CenarioDeReferencia.Parametros());

        resultado.PotesNoPool.Should().Be(18);
    }
}
