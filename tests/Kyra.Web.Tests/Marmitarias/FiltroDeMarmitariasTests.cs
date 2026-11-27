using Kyra.Web.Marmitarias;

namespace Kyra.Web.Tests.Marmitarias;

public class FiltroDeMarmitariasTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("marmitas")]
    [InlineData("11222333")]
    [InlineData("11.222.333/0001-81")]
    public void Corresponde_BuscaPorNomeOuCnpj_RetornaVerdadeiro(string? busca)
    {
        bool corresponde = FiltroDeMarmitarias.Corresponde(MarmitariaDeTeste.Resumo("Marmitas da Ana", "11.222.333/0001-81"), busca);

        corresponde.Should().BeTrue();
    }

    [Fact]
    public void Corresponde_TermoAusente_RetornaFalso()
    {
        bool corresponde = FiltroDeMarmitarias.Corresponde(MarmitariaDeTeste.Resumo("Marmitas da Ana", "11.222.333/0001-81"), "Bento");

        corresponde.Should().BeFalse();
    }
}
