using Kyra.Web.Components.Mapa;
using Kyra.Web.Marmitarias;

namespace Kyra.Web.Tests.Marmitarias;

public class MarcadoresDeMarmitariasTests
{
    [Fact]
    public void De_MarmitariasComESemLocalizacao_IgnoraAsSemLocalizacao()
    {
        IReadOnlyList<MarcadorDoMapa> marcadores = MarcadoresDeMarmitarias.De(
        [
            MarmitariaDeTeste.Resumo("Com local", "11.222.333/0001-81", -30.03, -51.23),
            MarmitariaDeTeste.Resumo("Sem local", "12.345.678/0001-95"),
        ]);

        marcadores.Should().Equal(new MarcadorDoMapa(-30.03, -51.23, "Com local"));
    }
}
