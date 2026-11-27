using System.Net;
using Kyra.Web.Api;
using Kyra.Web.Api.Modelos;
using Kyra.Web.Marmitarias;
using RichardSzalay.MockHttp;

namespace Kyra.Web.Tests.Api;

public sealed class MarmitariasApiClientTests : IDisposable
{
    private const string Rota = MarmitariaDeTeste.UrlBase + "api/marmitarias";
    private const string TipoProblema = "application/problem+json";

    private const string ListaComUmaMarmitaria =
        """[{"id":"8877e04d-c36f-42a0-8ea1-0c7dc3484aaa","nomeFantasia":"Marmitas da Ana","cnpj":"11.222.333/0001-81","endereco":"Rua X","ativa":true}]""";

    private const string ProblemaDeValidacao =
        """{"title":"Um ou mais campos são inválidos.","status":400,"errors":{"Cnpj":["CNPJ inválido."]}}""";

    private readonly MockHttpMessageHandler _http = new();

    [Fact]
    public async Task ListarAsync_RespostaOk_LeAsMarmitarias()
    {
        _http.When(HttpMethod.Get, Rota).Respond("application/json", ListaComUmaMarmitaria);

        RespostaDaApi<IReadOnlyList<MarmitariaResumo>> resposta = await CriarCliente().ListarAsync(CancellationToken.None);

        resposta.EhSucesso.Should().BeTrue();
        resposta.Valor.Should().ContainSingle().Which.NomeFantasia.Should().Be("Marmitas da Ana");
    }

    [Fact]
    public async Task CriarAsync_Resposta400_LeTituloEErrosPorCampo()
    {
        _http.When(HttpMethod.Post, Rota).Respond(HttpStatusCode.BadRequest, TipoProblema, ProblemaDeValidacao);
        CriarMarmitariaRequisicao requisicao = new("123", new MarmitariaFormulario().ParaDados());

        RespostaDaApi<IdResposta> resposta = await CriarCliente().CriarAsync(requisicao, CancellationToken.None);

        resposta.MensagemDeErro.Should().Be("Um ou mais campos são inválidos.");
        resposta.ErrosPorCampo.Should().ContainKey("Cnpj").WhoseValue.Should().Equal("CNPJ inválido.");
    }

    [Fact]
    public async Task ObterAsync_Resposta404_LeMensagem()
    {
        var id = Guid.NewGuid();
        string problema = $$"""{"title":"Marmitaria {{id}} não encontrada.","status":404}""";
        _http.When(HttpMethod.Get, $"{Rota}/{id}").Respond(HttpStatusCode.NotFound, TipoProblema, problema);

        RespostaDaApi<MarmitariaDetalhe> resposta = await CriarCliente().ObterAsync(id, CancellationToken.None);

        resposta.MensagemDeErro.Should().Be($"Marmitaria {id} não encontrada.");
        resposta.ErrosPorCampo.Should().BeEmpty();
    }

    [Fact]
    public async Task ListarAsync_Resposta500SemJson_UsaMensagemPadrao()
    {
        _http.When(HttpMethod.Get, Rota).Respond(HttpStatusCode.InternalServerError, "text/plain", "falhou");

        RespostaDaApi<IReadOnlyList<MarmitariaResumo>> resposta = await CriarCliente().ListarAsync(CancellationToken.None);

        resposta.MensagemDeErro.Should().Be("A API respondeu com erro 500.");
    }

    [Fact]
    public async Task ListarAsync_ApiFora_InformaFalhaDeConexao()
    {
        _http.When(HttpMethod.Get, Rota).Throw(new HttpRequestException("conexão recusada"));

        RespostaDaApi<IReadOnlyList<MarmitariaResumo>> resposta = await CriarCliente().ListarAsync(CancellationToken.None);

        resposta.MensagemDeErro.Should().StartWith("Não foi possível conectar à API");
    }

    public void Dispose() => _http.Dispose();

    private MarmitariasApiClient CriarCliente()
    {
        var cliente = _http.ToHttpClient();
        cliente.BaseAddress = new Uri(MarmitariaDeTeste.UrlBase);

        return new MarmitariasApiClient(cliente);
    }
}
