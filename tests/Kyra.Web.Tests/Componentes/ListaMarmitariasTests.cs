using Bunit;
using Kyra.Web.Components.Pages.Marmitarias;
using RichardSzalay.MockHttp;

namespace Kyra.Web.Tests.Componentes;

public sealed class ListaMarmitariasTests : TestContext
{
    private const string Rota = MarmitariaDeTeste.UrlBase + "api/marmitarias";

    private const string ListaComDuasMarmitarias =
        """
        [{"id":"8877e04d-c36f-42a0-8ea1-0c7dc3484aaa","nomeFantasia":"Marmitas da Ana","cnpj":"11.222.333/0001-81","endereco":"Rua X","ativa":true},
         {"id":"9977e04d-c36f-42a0-8ea1-0c7dc3484aaa","nomeFantasia":"Bento Fit","cnpj":"12.345.678/0001-95","endereco":"Rua Y","ativa":false}]
        """;

    private readonly MockHttpMessageHandler _http = new();

    public ListaMarmitariasTests()
    {
        ContextoDeTesteDaWeb.Configurar(this, _http);
    }

    [Fact]
    public void Renderizar_ApiComDuasMarmitarias_MostraUmaLinhaPorMarmitaria()
    {
        _http.When(HttpMethod.Get, Rota).Respond("application/json", ListaComDuasMarmitarias);

        IRenderedComponent<ListaMarmitarias> pagina = RenderComponent<ListaMarmitarias>();

        pagina.WaitForAssertion(() => pagina.FindAll("tbody tr").Should().HaveCount(2));
        pagina.Markup.Should().Contain("Marmitas da Ana").And.Contain("Inativa");
    }

    [Fact]
    public void Renderizar_ApiFora_MostraMensagemDeErro()
    {
        _http.When(HttpMethod.Get, Rota).Throw(new HttpRequestException());

        IRenderedComponent<ListaMarmitarias> pagina = RenderComponent<ListaMarmitarias>();

        pagina.WaitForAssertion(() => pagina.Markup.Should().Contain("Não foi possível conectar à API"));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _http.Dispose();
        }

        base.Dispose(disposing);
    }
}
