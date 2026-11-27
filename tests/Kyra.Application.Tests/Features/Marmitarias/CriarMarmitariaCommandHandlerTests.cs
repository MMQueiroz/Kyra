using Kyra.Application.Abstracoes;
using Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;
using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;
using Kyra.Domain.Resultados;
using NSubstitute;

namespace Kyra.Application.Tests.Features.Marmitarias;

public class CriarMarmitariaCommandHandlerTests
{
    private readonly IMarmitariaRepository _repositorio = Substitute.For<IMarmitariaRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_CnpjNovo_AdicionaESalva()
    {
        CriarMarmitariaCommandHandler handler = new(_repositorio, _unitOfWork);
        CriarMarmitariaCommand command = new(MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Entrada());

        Result<CriarMarmitariaResponse> resultado = await handler.Handle(command, CancellationToken.None);

        resultado.IsSuccess.Should().BeTrue();
        await _repositorio.Received(1).AdicionarAsync(
            Arg.Is<Marmitaria>(marmitaria => marmitaria.Id == resultado.Value.Id), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CnpjJaCadastrado_RetornaConflitoSemSalvar()
    {
        _repositorio.ExisteComCnpjAsync(Arg.Any<Cnpj>(), Arg.Any<CancellationToken>()).Returns(true);
        CriarMarmitariaCommandHandler handler = new(_repositorio, _unitOfWork);
        CriarMarmitariaCommand command = new(MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Entrada());

        Result<CriarMarmitariaResponse> resultado = await handler.Handle(command, CancellationToken.None);

        resultado.Error?.Tipo.Should().Be(TipoErro.Conflito);
        await _unitOfWork.DidNotReceive().SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }
}
