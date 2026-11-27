using System.Net.Http.Json;
using Kyra.Web.Api.Modelos;

namespace Kyra.Web.Api;

/// <summary>
/// Chamadas HTTP aos endpoints de marmitarias da Kyra.Api.
/// </summary>
public sealed class MarmitariasApiClient
{
    private const string Rota = "api/marmitarias";

    private readonly HttpClient _http;

    public MarmitariasApiClient(HttpClient http)
    {
        _http = http;
    }

    public Task<RespostaDaApi<IReadOnlyList<MarmitariaResumo>>> ListarAsync(CancellationToken cancellationToken)
    {
        return ChamadaDaApi.ExecutarAsync<IReadOnlyList<MarmitariaResumo>>(
            token => _http.GetAsync(Rota, token), cancellationToken);
    }

    public Task<RespostaDaApi<MarmitariaDetalhe>> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return ChamadaDaApi.ExecutarAsync<MarmitariaDetalhe>(
            token => _http.GetAsync($"{Rota}/{id}", token), cancellationToken);
    }

    public Task<RespostaDaApi<IdResposta>> CriarAsync(CriarMarmitariaRequisicao requisicao, CancellationToken cancellationToken)
    {
        return ChamadaDaApi.ExecutarAsync<IdResposta>(
            token => _http.PostAsJsonAsync(Rota, requisicao, OpcoesJsonDaApi.Padrao, token), cancellationToken);
    }

    public Task<RespostaDaApi<IdResposta>> AtualizarAsync(
        Guid id,
        DadosMarmitariaRequisicao dados,
        CancellationToken cancellationToken)
    {
        return ChamadaDaApi.ExecutarAsync<IdResposta>(
            token => _http.PutAsJsonAsync($"{Rota}/{id}", dados, OpcoesJsonDaApi.Padrao, token), cancellationToken);
    }
}
