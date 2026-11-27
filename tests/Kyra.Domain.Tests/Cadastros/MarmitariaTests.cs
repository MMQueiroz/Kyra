using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.Cadastros;

public class MarmitariaTests
{
    [Fact]
    public void Construtor_DadosValidos_CopiaOsDados()
    {
        Marmitaria marmitaria = new(Guid.NewGuid(), MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Dados());

        marmitaria.NomeFantasia.Should().Be("Marmitas da Ana");
        marmitaria.Ativa.Should().BeTrue();
    }

    [Fact]
    public void Construtor_CnpjVazio_LancaArgumentException()
    {
        Action criar = () => _ = new Marmitaria(Guid.NewGuid(), default(Cnpj), MarmitariaDeTeste.Dados());

        criar.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Construtor_IdVazio_LancaArgumentException()
    {
        Action criar = () => _ = new Marmitaria(Guid.Empty, MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Dados());

        criar.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Atualizar_NovosDados_SubstituiDadosEMantemCnpj()
    {
        Marmitaria marmitaria = new(Guid.NewGuid(), MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Dados());

        marmitaria.Atualizar(MarmitariaDeTeste.Dados("Ana Marmitas"));

        marmitaria.NomeFantasia.Should().Be("Ana Marmitas");
        marmitaria.Cnpj.Should().Be(MarmitariaDeTeste.CnpjValido);
    }
}
