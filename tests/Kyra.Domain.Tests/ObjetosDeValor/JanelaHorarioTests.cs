using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.ObjetosDeValor;

public class JanelaHorarioTests
{
    [Fact]
    public void Construtor_FimAntesDoInicio_LancaArgumentException()
    {
        Action criar = () => _ = new JanelaHorario(new TimeOnly(14, 0), new TimeOnly(8, 0));

        criar.Should().Throw<ArgumentException>();
    }
}
