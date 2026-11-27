using Kyra.Domain.Custos;

namespace Kyra.Domain.Tests.Custos;

public class CalculadoraDeCustoLogisticoTests
{
    private const decimal Tolerancia = 0.0001m;

    [Fact]
    public void Calcular_MotoristaClt_RetornaComponentesDoCenarioDeReferencia()
    {
        ResultadoLogistica resultado = CalculadoraDeCustoLogistico.Calcular(
            CenarioDeReferencia.Veiculo(),
            CenarioDeReferencia.MotoristaClt(),
            CenarioDeReferencia.Rotas(),
            CenarioDeReferencia.Parametros());

        resultado.DistanciaMes.Quilometros.Should().BeApproximately(800d, 1e-9);
        resultado.DuracaoMes.Horas.Should().BeApproximately(80d, 1e-9);
        resultado.CustoEnergia.Reais.Should().BeApproximately(120m, Tolerancia);
        resultado.CustoManutencao.Reais.Should().BeApproximately(160m, Tolerancia);
        resultado.CustoMotorista.Reais.Should().BeApproximately(4_000m, Tolerancia);
        resultado.CustoVeiculoFixo.Reais.Should().BeApproximately(360m, Tolerancia);
        resultado.Total.Reais.Should().BeApproximately(4_640m, Tolerancia);
    }

    [Fact]
    public void Calcular_MotoristaClt_InformaOcupacaoParcial()
    {
        ResultadoLogistica resultado = CalculadoraDeCustoLogistico.Calcular(
            CenarioDeReferencia.Veiculo(),
            CenarioDeReferencia.MotoristaClt(),
            CenarioDeReferencia.Rotas(),
            CenarioDeReferencia.Parametros());

        resultado.OcupacaoMotorista.Fracao.Should().BeApproximately(80m / 176m, Tolerancia);
    }

    [Fact]
    public void Calcular_MotoristaPj_CobraApenasHorasDeRota()
    {
        ResultadoLogistica resultado = CalculadoraDeCustoLogistico.Calcular(
            CenarioDeReferencia.Veiculo(),
            CenarioDeReferencia.MotoristaPj(),
            CenarioDeReferencia.Rotas(),
            CenarioDeReferencia.Parametros());

        resultado.CustoMotorista.Reais.Should().BeApproximately(2_000m, Tolerancia);
    }

    [Fact]
    public void Calcular_MembroQueNaoEhMotorista_LancaArgumentException()
    {
        Action calcular = () => CalculadoraDeCustoLogistico.Calcular(
            CenarioDeReferencia.Veiculo(),
            CenarioDeReferencia.OperadorLavagem(),
            CenarioDeReferencia.Rotas(),
            CenarioDeReferencia.Parametros());

        calcular.Should().Throw<ArgumentException>();
    }
}
