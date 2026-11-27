using System.Net;
using System.Text.Json;
using AngleSharp.Dom;
using Bunit;
using Kyra.Web.Api;
using Kyra.Web.Api.Modelos;
using Kyra.Web.Components.Pages.Marmitarias;
using RichardSzalay.MockHttp;

namespace Kyra.Web.Tests.Componentes;

public sealed class EditarMarmitariaTests : TestContext
{
    private const string Rota = MarmitariaDeTeste.UrlBase + "api/marmitarias";

    private const string ProblemaDeValidacao =
        """{"title":"Um ou mais campos são inválidos.","status":400,"errors":{"Cnpj":["CNPJ inválido."]}}""";

    private readonly MockHttpMessageHandler _http = new();

    public EditarMarmitariaTests()
    {
        ContextoDeTesteDaWeb.Configurar(this, _http);
    }

    [Fact]
    public void Salvar_ApiRecusaCnpj_MostraErroNoCampo()
    {
        _http.When(HttpMethod.Post, Rota).Respond(HttpStatusCode.BadRequest, "application/problem+json", ProblemaDeValidacao);
        IRenderedComponent<EditarMarmitaria> pagina = RenderComponent<EditarMarmitaria>();

        BotaoSalvar(pagina).Click();

        pagina.WaitForAssertion(() => pagina.Markup.Should().Contain("CNPJ inválido.").And.Contain("Um ou mais campos são inválidos."));
    }

    [Fact]
    public void Renderizar_MarmitariaExistente_CarregaDadosEBloqueiaCnpj()
    {
        MarmitariaDetalhe detalhe = MarmitariaDeTeste.Detalhe();
        string json = JsonSerializer.Serialize(detalhe, OpcoesJsonDaApi.Padrao);
        _http.When(HttpMethod.Get, $"{Rota}/{detalhe.Id}").Respond("application/json", json);

        IRenderedComponent<EditarMarmitaria> pagina = RenderComponent<EditarMarmitaria>(
            parametros => parametros.Add(componente => componente.Id, detalhe.Id));

        pagina.WaitForAssertion(() => pagina.FindAll("input[value='Marmitas da Ana']").Should().ContainSingle());
        pagina.Find("input[value='11.222.333/0001-81']").HasAttribute("disabled").Should().BeTrue();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _http.Dispose();
        }

        base.Dispose(disposing);
    }

    private static IElement BotaoSalvar(IRenderedComponent<EditarMarmitaria> pagina) =>
        pagina.FindAll("button").Single(botao => botao.TextContent.Contains("Salvar", StringComparison.Ordinal));
}
