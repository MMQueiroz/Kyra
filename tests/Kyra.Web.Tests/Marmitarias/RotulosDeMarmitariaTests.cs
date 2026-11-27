using Kyra.Web.Api.Modelos;
using Kyra.Web.Marmitarias;

namespace Kyra.Web.Tests.Marmitarias;

public class RotulosDeMarmitariaTests
{
    [Theory]
    [InlineData(DayOfWeek.Monday, "Seg")]
    [InlineData(DayOfWeek.Saturday, "Sáb")]
    public void DoDiaDaSemana_Dia_RetornaAbreviacaoEmPortugues(DayOfWeek dia, string esperado)
    {
        string rotulo = RotulosDeMarmitaria.DoDiaDaSemana(dia);

        rotulo.Should().Be(esperado);
    }

    [Fact]
    public void DoTipoVenda_KitAvulso_RetornaTextoComEspaco()
    {
        string rotulo = RotulosDeMarmitaria.DoTipoVenda(TipoVenda.KitAvulso);

        rotulo.Should().Be("Kit avulso");
    }
}
