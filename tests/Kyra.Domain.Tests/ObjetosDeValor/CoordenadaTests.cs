using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.ObjetosDeValor;

public class CoordenadaTests
{
    [Theory]
    [InlineData(-90.1, 0)]
    [InlineData(90.1, 0)]
    [InlineData(0, -180.1)]
    [InlineData(0, 180.1)]
    public void Construtor_ForaDosLimites_LancaArgumentOutOfRangeException(double latitude, double longitude)
    {
        Action criar = () => _ = new Coordenada(latitude, longitude);

        criar.Should().Throw<ArgumentOutOfRangeException>();
    }
}
