using Kyra.Domain.Cadastros;
using Kyra.Domain.Tests.Custos;

namespace Kyra.Domain.Tests.Cadastros;

public class VeiculoTests
{
    [Fact]
    public void CustoFixoMensal_DepreciacaoESeguros_SomaDepreciacaoComAnuaisDivididosPorDoze()
    {
        // 200 de depreciação + (1.200 + 600 + 120) ÷ 12 = 360
        decimal custo = CenarioDeReferencia.Veiculo().CustoFixoMensal.Reais;

        custo.Should().Be(360m);
    }

    [Fact]
    public void CapacidadePotes_Zero_LancaArgumentOutOfRangeException()
    {
        Veiculo referencia = CenarioDeReferencia.Veiculo();

        Action criar = () => _ = new Veiculo
        {
            Descricao = referencia.Descricao,
            CapacidadePotes = 0,
            TipoEnergia = referencia.TipoEnergia,
            RendimentoKmPorUnidade = referencia.RendimentoKmPorUnidade,
            PrecoEnergiaPorUnidade = referencia.PrecoEnergiaPorUnidade,
            ManutencaoPorKm = referencia.ManutencaoPorKm,
            Depreciacao = referencia.Depreciacao,
            VelocidadeMediaUrbanaKmH = referencia.VelocidadeMediaUrbanaKmH,
        };

        criar.Should().Throw<ArgumentOutOfRangeException>();
    }
}
