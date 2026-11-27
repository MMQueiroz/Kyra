using Kyra.Application.Abstracoes;
using Kyra.Application.Features.Marmitarias.Commands.AtualizarMarmitaria;
using Kyra.Domain.Cadastros;
using Kyra.Domain.Resultados;
using NSubstitute;

namespace Kyra.Application.Tests.Features.Marmitarias;

public class AtualizarMarmitariaCommandHandlerTests
{
    private readonly IMarmitariaRepository _repositorio = Substitute.For<IMarmitariaRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_MarmitariaExistente_AtualizaESalva()
    {
        Marmitaria marmitaria = MarmitariaDeTeste.Entidade();
        _repositorio.ObterPorIdAsync(marmitaria.Id, Arg.Any<CancellationToken>()).Returns(marmitaria);
        AtualizarMarmitariaCommandHandler handler = new(_repositorio, _unitOfWork);

        Result<AtualizarMarmitariaResponse> resultado = await handler.Handle(
            new AtualizarMarmitariaCommand(marmitaria.Id, MarmitariaDeTeste.Entrada("Ana Marmitas")), CancellationToken.None);

        resultado.IsSuccess.Should().BeTrue();
        marmitaria.NomeFantasia.Should().Be("Ana Marmitas");
        await _unitOfWork.Received(1).SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MarmitariaInexistente_RetornaNaoEncontrado()
    {
        AtualizarMarmitariaCommandHandler handler = new(_repositorio, _unitOfWork);

        Result<AtualizarMarmitariaResponse> resultado = await handler.Handle(
            new AtualizarMarmitariaCommand(Guid.NewGuid(), MarmitariaDeTeste.Entrada()), CancellationToken.None);

        resultado.Error?.Tipo.Should().Be(TipoErro.NaoEncontrado);
        await _unitOfWork.DidNotReceive().SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }
}
