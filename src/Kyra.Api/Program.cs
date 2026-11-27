using System.Text.Json.Serialization;
using Kyra.Api.Middlewares;
using Kyra.Application;
using Kyra.Infrastructure;
using Kyra.Infrastructure.Persistencia;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(opcoes => opcoes.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorGlobalDeExcecoes>();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

WebApplication app = builder.Build();

app.UseExceptionHandler();

if (app.Configuration.GetValue<bool>("Persistencia:AplicarMigracoesAoIniciar"))
{
    await MigradorDoBanco.AplicarMigracoesAsync(app.Services, CancellationToken.None);
}

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

await app.RunAsync();

/// <summary>
/// Ponto de entrada da API; público para os testes de integração (WebApplicationFactory).
/// </summary>
public partial class Program
{
    /// <summary>
    /// Cria uma instância de <see cref="Program"/>. Usado apenas pelo host.
    /// </summary>
    protected Program()
    {
    }
}
