using Kyra.Domain.Cadastros;

namespace Kyra.Domain.Tests.Cadastros;

public class DadosMarmitariaTests
{
    [Fact]
    public void DiasEntregaPotes_Vazio_LancaArgumentException()
    {
        Action criar = () => _ = MarmitariaDeTeste.Dados() with { DiasEntregaPotes = new HashSet<DayOfWeek>() };

        criar.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void NomeFantasia_EmBranco_LancaArgumentException()
    {
        Action criar = () => MarmitariaDeTeste.Dados("  ");

        criar.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void NomeFantasia_ComEspacos_RemoveEspacosDasPontas()
    {
        DadosMarmitaria dados = MarmitariaDeTeste.Dados("  Marmitas da Ana  ");

        dados.NomeFantasia.Should().Be("Marmitas da Ana");
    }
}
