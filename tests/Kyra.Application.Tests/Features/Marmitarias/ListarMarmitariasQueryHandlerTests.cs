using Kyra.Application.Abstracoes;
using Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;
using Kyra.Domain.Cadastros;
using Kyra.Domain.Resultados;
using NSubstitute;

namespace Kyra.Application.Tests.Features.Marmitarias;

public class ListarMarmitariasQueryHandlerTests
{
    [Fact]
    public async Task Handle_MarmitariasGravadas_RetornaResumos()
    {
        Marmitaria marmitaria = MarmitariaDeTeste.Entidade();
        IMarmitariaRepository repositorio = Substitute.For<IMarmitariaRepository>();
        repositorio.ListarAsync(Arg.Any<CancellationToken>()).Returns([marmitaria]);
        ListarMarmitariasQueryHandler handler = new(repositorio);

        Result<IReadOnlyList<MarmitariaResumoDto>> resultado = await handler.Handle(new ListarMarmitariasQuery(), CancellationToken.None);

        resultado.Value.Should().ContainSingle().Which.Should().Be(new MarmitariaResumoDto
        {
            Id = marmitaria.Id,
            NomeFantasia = "Marmitas da Ana",
            Cnpj = MarmitariaDeTeste.CnpjValido,
            Endereco = "Rua X, 100 - Porto Alegre - RS",
            Ativa = true,
        });
    }
}
