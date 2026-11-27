using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kyra.Application.Features.Marmitarias;
using Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;
using Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;
using Kyra.Application.Features.Marmitarias.Queries.ObterMarmitariaPorId;
using Kyra.Domain.Cadastros;
using Microsoft.AspNetCore.Mvc;

namespace Kyra.Api.IntegrationTests.Controllers;

public class MarmitariasControllerTests : IClassFixture<KyraApiFactory>
{
    private const string Rota = "api/marmitarias";

    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly HttpClient _cliente;

    public MarmitariasControllerTests(KyraApiFactory api)
    {
        _cliente = api.CreateClient();
    }

    [Fact]
    public async Task Criar_DadosValidos_Retorna201EPermiteObter()
    {
        HttpResponseMessage resposta = await _cliente.PostAsJsonAsync(Rota, Command("12345678000195", "Marmitas da Ana"), _json);

        resposta.StatusCode.Should().Be(HttpStatusCode.Created);
        CriarMarmitariaResponse? criada = await resposta.Content.ReadFromJsonAsync<CriarMarmitariaResponse>(_json);
        MarmitariaDto? dto = await _cliente.GetFromJsonAsync<MarmitariaDto>(resposta.Headers.Location, _json);
        dto?.Id.Should().Be(criada?.Id ?? Guid.Empty);
        dto?.Cnpj.Should().Be("12.345.678/0001-95");
        dto?.DiasEntregaPotes.Should().Equal(DayOfWeek.Monday, DayOfWeek.Thursday);
    }

    [Fact]
    public async Task Criar_CnpjDuplicado_Retorna409()
    {
        await _cliente.PostAsJsonAsync(Rota, Command("98765432000198", "Primeira"), _json);

        HttpResponseMessage resposta = await _cliente.PostAsJsonAsync(Rota, Command("98.765.432/0001-98", "Segunda"), _json);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Criar_CnpjInvalido_Retorna400ComCampo()
    {
        HttpResponseMessage resposta = await _cliente.PostAsJsonAsync(Rota, Command("11.222.333/0001-82", "Inválida"), _json);

        resposta.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ValidationProblemDetails? problema = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>(_json);
        problema?.Errors.Should().ContainKey("Cnpj");
    }

    [Fact]
    public async Task ObterPorId_Inexistente_Retorna404()
    {
        HttpResponseMessage resposta = await _cliente.GetAsync($"{Rota}/{Guid.NewGuid()}");

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Atualizar_MarmitariaExistente_Retorna200EGravaDados()
    {
        HttpResponseMessage criacao = await _cliente.PostAsJsonAsync(Rota, Command("45678912000155", "Antes"), _json);
        CriarMarmitariaResponse? criada = await criacao.Content.ReadFromJsonAsync<CriarMarmitariaResponse>(_json);

        HttpResponseMessage resposta = await _cliente.PutAsJsonAsync($"{Rota}/{criada?.Id}", Dados("Depois"), _json);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);
        MarmitariaDto? dto = await _cliente.GetFromJsonAsync<MarmitariaDto>($"{Rota}/{criada?.Id}", _json);
        dto?.NomeFantasia.Should().Be("Depois");
    }

    [Fact]
    public async Task Listar_ComMarmitariaCriada_RetornaResumo()
    {
        await _cliente.PostAsJsonAsync(Rota, Command("11144477700061", "Listada"), _json);

        IReadOnlyList<MarmitariaResumoDto>? lista = await _cliente.GetFromJsonAsync<IReadOnlyList<MarmitariaResumoDto>>(Rota, _json);

        lista.Should().Contain(resumo => resumo.NomeFantasia == "Listada");
    }

    private static CriarMarmitariaCommand Command(string cnpj, string nomeFantasia) => new(cnpj, Dados(nomeFantasia));

    private static DadosMarmitariaInput Dados(string nomeFantasia)
    {
        return new DadosMarmitariaInput
        {
            NomeFantasia = nomeFantasia,
            Endereco = "Rua X, 100 - Porto Alegre - RS",
            Latitude = -30.03,
            Longitude = -51.23,
            TipoVenda = TipoVenda.Assinatura,
            PrecoMedioMarmitaReais = 25.90m,
            CustoEmbalagemAtualReais = 0.85m,
            DiasEntregaPotes = [DayOfWeek.Thursday, DayOfWeek.Monday],
        };
    }
}
