using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.ObjetosDeValor;

public class DuracaoTests
{
    [Fact]
    public void DeMinutos_NoventaMinutos_RetornaUmaHoraEMeia()
    {
        var duracao = Duracao.DeMinutos(90);

        duracao.Horas.Should().BeApproximately(1.5, 1e-9);
    }

    [Fact]
    public void DeHoras_ValorInfinito_LancaArgumentOutOfRangeException()
    {
        Action criar = () => Duracao.DeHoras(double.PositiveInfinity);

        criar.Should().Throw<ArgumentOutOfRangeException>();
    }
}
