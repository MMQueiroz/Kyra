using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.ObjetosDeValor;

public class DinheiroTests
{
    [Fact]
    public void DeReais_ValorNegativo_LancaArgumentOutOfRangeException()
    {
        Action criar = () => Dinheiro.DeReais(-0.01m);

        criar.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Somar_VariosValores_RetornaSoma()
    {
        var soma = Dinheiro.Somar([Dinheiro.DeReais(1.10m), Dinheiro.DeReais(2.20m)]);

        soma.Should().Be(Dinheiro.DeReais(3.30m));
    }

    [Fact]
    public void OperadorDivisao_DivisorZero_LancaArgumentOutOfRangeException()
    {
        Func<Dinheiro> dividir = () => Dinheiro.DeReais(10m) / 0m;

        dividir.Should().Throw<ArgumentOutOfRangeException>();
    }
}
