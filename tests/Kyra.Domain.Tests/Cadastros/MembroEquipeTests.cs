using Kyra.Domain.Tests.Custos;

namespace Kyra.Domain.Tests.Cadastros;

public class MembroEquipeTests
{
    [Fact]
    public void CustoMensal_SalarioComEncargosEBeneficios_RetornaCustoTotal()
    {
        // 2.000 × (1 + 0,80) + 400 = 4.000
        decimal custo = CenarioDeReferencia.MotoristaClt().CustoMensal.Reais;

        custo.Should().Be(4_000m);
    }

    [Fact]
    public void CustoHora_CustoMensalPorHorasMes_RetornaValorPorHora()
    {
        // 4.400 ÷ 176 = 25
        decimal custoHora = CenarioDeReferencia.MotoristaPj().CustoHora.Reais;

        custoHora.Should().Be(25m);
    }
}
