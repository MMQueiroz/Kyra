using MediatR;
using Microsoft.Extensions.DependencyInjection;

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
}
