using Bunit;
using Kyra.Web.Api;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using RichardSzalay.MockHttp;

namespace Kyra.Web.Tests.Componentes;

/// <summary>
/// Prepara o contexto do bUnit com MudBlazor, JavaScript simulado e o cliente da API apontando para HTTP simulado.
/// </summary>
internal static class ContextoDeTesteDaWeb
{
    public static void Configurar(TestContext contexto, MockHttpMessageHandler http)
    {
        contexto.JSInterop.Mode = JSRuntimeMode.Loose;
        contexto.JSInterop.SetupModule("./js/mapa.js").Mode = JSRuntimeMode.Loose;
        contexto.Services.AddMudServices();

        var cliente = http.ToHttpClient();
        cliente.BaseAddress = new Uri(MarmitariaDeTeste.UrlBase);
        contexto.Services.AddSingleton(new MarmitariasApiClient(cliente));

        // Os componentes com lista suspensa exigem o provedor na árvore, como no MainLayout.
        contexto.RenderComponent<MudPopoverProvider>();
    }
}
