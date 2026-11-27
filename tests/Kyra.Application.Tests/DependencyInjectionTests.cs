using Kyra.Application.Abstracoes;
using Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;
using Kyra.Application.Tests.Features.Marmitarias;
using Kyra.Domain.Resultados;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Kyra.Application.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_ColecaoVazia_RegistraMediator()
    {
        ServiceCollection services = new();

        services.AddApplication();

        using ServiceProvider provider = services.BuildServiceProvider();
        provider.GetService<IMediator>().Should().NotBeNull();
    }

    [Fact]
    public async Task AddApplication_CommandInvalido_ValidacaoNoPipelineImpedeOHandler()
    {
        ServiceCollection services = new();
        services.AddApplication();
        IMarmitariaRepository repositorio = Substitute.For<IMarmitariaRepository>();
        services.AddSingleton(repositorio);
        services.AddSingleton(Substitute.For<IUnitOfWork>());
        await using ServiceProvider provider = services.BuildServiceProvider();

        Result<CriarMarmitariaResponse> resultado = await provider.GetRequiredService<ISender>()
            .Send(new CriarMarmitariaCommand("123", MarmitariaDeTeste.Entrada()));

        resultado.Error?.Tipo.Should().Be(TipoErro.Validacao);
        repositorio.ReceivedCalls().Should().BeEmpty();
    }
}
