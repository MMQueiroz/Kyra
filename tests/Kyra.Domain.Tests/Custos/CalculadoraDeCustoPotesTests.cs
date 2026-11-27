using Kyra.Domain.Custos;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.Custos;

public class CalculadoraDeCustoPotesTests
{
    private const decimal Tolerancia = 0.0001m;

    [Fact]
    public void Calcular_SemCaucao_RetornaReposicaoEInvestimento()
    {
        ResultadoPotes resultado = CalculadoraDeCustoPotes.Calcular(240d, 150, CenarioDeReferencia.Pote());

        resultado.CustoReposicao.Reais.Should().BeApproximately(48m, Tolerancia);
        resultado.ReembolsoCaucao.Should().Be(Dinheiro.Zero);
        resultado.CustoMensal.Reais.Should().BeApproximately(48m, Tolerancia);
        resultado.InvestimentoInicial.Reais.Should().BeApproximately(1_500m, Tolerancia);
    }

    [Fact]
    public void Calcular_CaucaoMenorQueOPreco_DescontaCaucaoDasPerdas()
    {
        // Perdas: 240 × 1% = 2,4 potes/mês × R$ 5,00 de caução = R$ 12.
        ResultadoPotes resultado = CalculadoraDeCustoPotes.Calcular(
            240d, 150, CenarioDeReferencia.Pote(Dinheiro.DeReais(5m)));

        resultado.ReembolsoCaucao.Reais.Should().BeApproximately(12m, Tolerancia);
        resultado.CustoMensal.Reais.Should().BeApproximately(36m, Tolerancia);
    }

    [Fact]
    public void Calcular_CaucaoMaiorQueOPreco_LimitaReembolsoAoPrecoDoPote()
    {
        // 2,4 potes perdidos × R$ 10,00 (preço do pote, não a caução de R$ 20).
        ResultadoPotes resultado = CalculadoraDeCustoPotes.Calcular(
            240d, 150, CenarioDeReferencia.Pote(Dinheiro.DeReais(20m)));

        resultado.ReembolsoCaucao.Reais.Should().BeApproximately(24m, Tolerancia);
    }
}
