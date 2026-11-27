using Kyra.Domain.Tests.Custos;

namespace Kyra.Domain.Tests.Cadastros;

public class PoteTests
{
    [Fact]
    public void CiclosEfetivos_PerdaDeUmPorCentoEVidaDeCemCiclos_RetornaCinquenta()
    {
        // 1 ÷ (0,01 + 1/100) = 50
        double ciclos = CenarioDeReferencia.Pote().CiclosEfetivos;

        ciclos.Should().BeApproximately(50d, 1e-9);
    }
}
