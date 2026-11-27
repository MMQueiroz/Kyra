using Kyra.Application.Abstracoes;
using Kyra.Application.Features.Marmitarias.Queries.ObterMarmitariaPorId;
using Kyra.Domain.Cadastros;
using Kyra.Domain.Resultados;
using NSubstitute;

namespace Kyra.Application.Tests.Features.Marmitarias;

public class ObterMarmitariaPorIdQueryHandlerTests
{
    private readonly IMarmitariaRepository _repositorio = Substitute.For<IMarmitariaRepository>();

    [Fact]
    public async Task Handle_MarmitariaExistente_RetornaDtoComCnpjFormatado()
    {
        Marmitaria marmitaria = MarmitariaDeTeste.Entidade();
        _repositorio.ObterPorIdAsync(marmitaria.Id, Arg.Any<CancellationToken>()).Returns(marmitaria);
        ObterMarmitariaPorIdQueryHandler handler = new(_repositorio);

        Result<MarmitariaDto> resultado = await handler.Handle(new ObterMarmitariaPorIdQuery(marmitaria.Id), CancellationToken.None);

        resultado.Value.Cnpj.Should().Be(MarmitariaDeTeste.CnpjValido);
        resultado.Value.DiasEntregaPotes.Should().Equal(DayOfWeek.Monday, DayOfWeek.Thursday);
    }

    [Fact]
    public async Task Handle_MarmitariaInexistente_RetornaNaoEncontrado()
    {
        ObterMarmitariaPorIdQueryHandler handler = new(_repositorio);

        Result<MarmitariaDto> resultado = await handler.Handle(new ObterMarmitariaPorIdQuery(Guid.NewGuid()), CancellationToken.None);

        resultado.Error?.Tipo.Should().Be(TipoErro.NaoEncontrado);
    }
}
