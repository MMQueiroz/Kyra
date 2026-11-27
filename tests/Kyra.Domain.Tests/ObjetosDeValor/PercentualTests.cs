using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.ObjetosDeValor;

public class PercentualTests
{
    [Fact]
    public void DePorcentagem_VinteECinco_ArmazenaFracao()
    {
        var percentual = Percentual.DePorcentagem(25m);

        percentual.Fracao.Should().Be(0.25m);
    }

    [Fact]
    public void DeFracao_ValorNegativo_LancaArgumentOutOfRangeException()
    {
        Action criar = () => Percentual.DeFracao(-0.1m);

        criar.Should().Throw<ArgumentOutOfRangeException>();
    }
}
