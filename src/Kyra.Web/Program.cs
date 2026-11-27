using Kyra.Web.Api;
using Kyra.Web.Components;
using MudBlazor.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string urlBaseApi = builder.Configuration["Api:UrlBase"] is { Length: > 0 } url
    ? url
    : throw new InvalidOperationException("Configure 'Api:UrlBase' com o endereço da Kyra.Api (variável de ambiente Api__UrlBase).");

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();
builder.Services.AddHttpClient<MarmitariasApiClient>(cliente => cliente.BaseAddress = new Uri(urlBaseApi));

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
