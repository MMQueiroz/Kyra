using Kyra.Application.Comportamentos;
using Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;
using Kyra.Application.Tests.Features.Marmitarias;
using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Tests.Comportamentos;

public class ValidationBehaviorTests
{
    private readonly ValidationBehavior<CriarMarmitariaCommand, Result<CriarMarmitariaResponse>> _behavior =
        new([new CriarMarmitariaCommandValidator()]);

    [Fact]
    public async Task Handle_EntradaInvalida_RetornaFalhaDeValidacaoSemChamarHandler()
    {
        bool handlerChamado = false;
        RequestHandlerDelegate<Result<CriarMarmitariaResponse>> next = () =>
        {
            handlerChamado = true;
            return Task.FromResult(Result.Success(new CriarMarmitariaResponse(Guid.NewGuid())));
        };

        Result<CriarMarmitariaResponse> resultado = await _behavior.Handle(
            new CriarMarmitariaCommand("123", MarmitariaDeTeste.Entrada()), next, CancellationToken.None);

        handlerChamado.Should().BeFalse();
        resultado.Error?.Tipo.Should().Be(TipoErro.Validacao);
        resultado.Error?.Campos.Should().ContainKey("Cnpj");
    }

    [Fact]
    public async Task Handle_EntradaValida_ChamaHandler()
    {
        var esperado = Result.Success(new CriarMarmitariaResponse(Guid.NewGuid()));

        Result<CriarMarmitariaResponse> resultado = await _behavior.Handle(
            new CriarMarmitariaCommand(MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Entrada()),
            () => Task.FromResult(esperado),
            CancellationToken.None);

        resultado.Should().BeSameAs(esperado);
    }
}
