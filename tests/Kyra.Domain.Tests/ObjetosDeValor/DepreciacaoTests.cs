using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.ObjetosDeValor;

public class DepreciacaoTests
{
    [Fact]
    public void CustoMensal_AquisicaoMenosResidualEmCincoAnos_DivideEmSessentaMeses()
    {
        Depreciacao depreciacao = new(Dinheiro.DeReais(15_000m), Dinheiro.DeReais(3_000m), 5);

        depreciacao.CustoMensal.Should().Be(Dinheiro.DeReais(200m));
    }

    [Fact]
    public void Construtor_ResidualMaiorQueAquisicao_LancaArgumentException()
    {
        Action criar = () => _ = new Depreciacao(Dinheiro.DeReais(1_000m), Dinheiro.DeReais(2_000m), 5);

        criar.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Construtor_VidaUtilZero_LancaArgumentOutOfRangeException()
    {
        Action criar = () => _ = new Depreciacao(Dinheiro.DeReais(1_000m), Dinheiro.Zero, 0);

        criar.Should().Throw<ArgumentOutOfRangeException>();
    }
}
