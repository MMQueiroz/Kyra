using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.ObjetosDeValor;

public class CnpjTests
{
    [Theory]
    [InlineData("11.222.333/0001-81")] // exemplo numérico clássico de CNPJ válido
    [InlineData("11222333000181")]
    [InlineData("12.ABC.345/01DE-35")] // exemplo alfanumérico publicado pela Receita Federal
    [InlineData("12abc34501de35")]
    public void EhValido_CnpjValido_RetornaVerdadeiro(string texto)
    {
        bool valido = Cnpj.EhValido(texto);

        valido.Should().BeTrue();
    }

    [Theory]
    [InlineData("11.222.333/0001-82")] // dígito verificador errado
    [InlineData("11111111111111")] // todos iguais
    [InlineData("1122233300018")] // 13 caracteres
    [InlineData("12.ABC.345/01DE-3A")] // dígito verificador não numérico
    [InlineData("")]
    [InlineData(null)]
    public void EhValido_CnpjInvalido_RetornaFalso(string? texto)
    {
        bool valido = Cnpj.EhValido(texto);

        valido.Should().BeFalse();
    }

    [Fact]
    public void Criar_ComMascara_ArmazenaSemMascaraEFormata()
    {
        var cnpj = Cnpj.Criar("12.abc.345/01de-35");

        cnpj.Valor.Should().Be("12ABC34501DE35");
        cnpj.Formatado.Should().Be("12.ABC.345/01DE-35");
    }

    [Fact]
    public void Criar_CnpjInvalido_LancaArgumentException()
    {
        Action criar = () => Cnpj.Criar("11.222.333/0001-82");

        criar.Should().Throw<ArgumentException>();
    }
}
