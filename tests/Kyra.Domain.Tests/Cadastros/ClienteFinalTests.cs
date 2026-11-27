using Kyra.Domain.Tests.Custos;

namespace Kyra.Domain.Tests.Cadastros;

public class ClienteFinalTests
{
    [Fact]
    public void PossuiLocalizacao_SemCoordenada_RetornaFalso()
    {
        bool possui = CenarioDeReferencia.Cliente(10, null).PossuiLocalizacao;

        possui.Should().BeFalse();
    }

    [Fact]
    public void ConsumoMedioSemanal_Negativo_LancaArgumentOutOfRangeException()
    {
        Action criar = () => CenarioDeReferencia.Cliente(-1, null);

        criar.Should().Throw<ArgumentOutOfRangeException>();
    }
}
