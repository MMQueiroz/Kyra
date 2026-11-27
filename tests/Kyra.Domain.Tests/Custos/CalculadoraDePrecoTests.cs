using Kyra.Domain.Cadastros;
using Kyra.Domain.Custos;
using Kyra.Domain.ObjetosDeValor;
using Kyra.Domain.Resultados;

namespace Kyra.Domain.Tests.Custos;

public class CalculadoraDePrecoTests
{
    [Fact]
    public void CalcularPrecoMarmita_MargemEImpostosValidos_DivideCustoPelaFracaoRestante()
    {
        // 69,00 ÷ (1 − 0,25 − 0,06) = 100,00
        Result<Dinheiro> preco = CalculadoraDePreco.CalcularPrecoMarmita(
            Dinheiro.DeReais(69m), CenarioDeReferencia.Parametros());

        preco.IsSuccess.Should().BeTrue();
        preco.Value.Reais.Should().BeApproximately(100m, 0.0001m);
    }

    [Fact]
    public void CalcularPrecoMarmita_MargemMaisImpostosEmCemPorCento_RetornaFalha()
    {
        ParametrosCenario parametros = new()
        {
            MargemLucro = Percentual.DePorcentagem(90),
            AliquotaImpostos = Percentual.DePorcentagem(10),
            TarifaAguaPorMetroCubico = Dinheiro.DeReais(10m),
            TarifaEnergiaPorKWh = Dinheiro.DeReais(1m),
            HorasLavagemPorDia = 8,
        };

        Result<Dinheiro> preco = CalculadoraDePreco.CalcularPrecoMarmita(Dinheiro.DeReais(10m), parametros);

        preco.Error.Should().Be(ErrosDoCalculoDeCusto.MargemEImpostosInviaveis);
    }
}
