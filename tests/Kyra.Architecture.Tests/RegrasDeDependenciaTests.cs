using System.Reflection;
using Kyra.Api.Controllers;
using Kyra.Application;
using Kyra.Domain.Resultados;
using NetArchTest.Rules;

namespace Kyra.Architecture.Tests;

/// <summary>
/// Regras de dependência entre camadas (CLAUDE.md, seção 4).
/// </summary>
public class RegrasDeDependenciaTests
{
    private const string Application = "Kyra.Application";
    private const string Infrastructure = "Kyra.Infrastructure";
    private const string Api = "Kyra.Api";
    private const string Web = "Kyra.Web";

    private static readonly Assembly _domainAssembly = typeof(Error).Assembly;
    private static readonly Assembly _applicationAssembly = typeof(DependencyInjection).Assembly;
    private static readonly Assembly _apiAssembly = typeof(MarmitariasController).Assembly;

    [Fact]
    public void Domain_NaoDependeDeOutrasCamadas()
    {
        TestResult resultado = Types.InAssembly(_domainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(Application, Infrastructure, Api, Web)
            .GetResult();

        resultado.FailingTypeNames.Should().BeNullOrEmpty();
    }

    [Fact]
    public void Domain_NaoDependeDeFrameworks()
    {
        TestResult resultado = Types.InAssembly(_domainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "MediatR", "FluentValidation", "Npgsql", "Microsoft.AspNetCore")
            .GetResult();

        resultado.FailingTypeNames.Should().BeNullOrEmpty();
    }

    [Fact]
    public void Application_NaoDependeDeInfraestruturaNemApresentacao()
    {
        TestResult resultado = Types.InAssembly(_applicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(Infrastructure, Api, Web)
            .GetResult();

        resultado.FailingTypeNames.Should().BeNullOrEmpty();
    }

    [Fact]
    public void Web_FalaComOBackendSoPorHttp()
    {
        AssemblyName[] referencias = Assembly.Load(Web).GetReferencedAssemblies();

        referencias.Select(referencia => referencia.Name)
            .Should().NotContain(["Kyra.Domain", Application, Infrastructure, Api]);
    }

    [Fact]
    public void ControllersDaApi_NaoAcessamBancoNemInfraestrutura()
    {
        TestResult resultado = Types.InAssembly(_apiAssembly)
            .That().ResideInNamespace("Kyra.Api.Controllers")
            .ShouldNot()
            .HaveDependencyOnAny(Infrastructure, "Microsoft.EntityFrameworkCore", "Npgsql")
            .GetResult();

        resultado.FailingTypeNames.Should().BeNullOrEmpty();
    }
}
