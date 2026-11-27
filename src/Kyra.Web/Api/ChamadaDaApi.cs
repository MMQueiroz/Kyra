using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Kyra.Web.Api;

/// <summary>
/// Envia uma requisição à API e converte a resposta em <see cref="RespostaDaApi{T}"/>,
/// lendo o <see cref="ProblemDetails"/> das falhas.
/// </summary>
public static class ChamadaDaApi
{
    private const string MensagemSemConexao = "Não foi possível conectar à API. Verifique se ela está rodando.";
    private const string MensagemRespostaVazia = "A API respondeu sem conteúdo.";

    public static async Task<RespostaDaApi<T>> ExecutarAsync<T>(
        Func<CancellationToken, Task<HttpResponseMessage>> enviar,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(enviar);

        HttpResponseMessage resposta;
        try
        {
            resposta = await enviar(cancellationToken);
        }
        catch (HttpRequestException)
        {
            return RespostaDaApi.Falha<T>(MensagemSemConexao);
        }

        using (resposta)
        {
            return resposta.IsSuccessStatusCode
                ? await LerSucessoAsync<T>(resposta, cancellationToken)
                : await LerFalhaAsync<T>(resposta, cancellationToken);
        }
    }

    private static async Task<RespostaDaApi<T>> LerSucessoAsync<T>(HttpResponseMessage resposta, CancellationToken cancellationToken)
    {
        T? valor = await resposta.Content.ReadFromJsonAsync<T>(OpcoesJsonDaApi.Padrao, cancellationToken);

        return valor is null ? RespostaDaApi.Falha<T>(MensagemRespostaVazia) : RespostaDaApi.Sucesso(valor);
    }

    private static async Task<RespostaDaApi<T>> LerFalhaAsync<T>(HttpResponseMessage resposta, CancellationToken cancellationToken)
    {
        string mensagemPadrao = $"A API respondeu com erro {(int)resposta.StatusCode}.";
        string? tipoConteudo = resposta.Content.Headers.ContentType?.MediaType;
        if (tipoConteudo is null || !tipoConteudo.Contains("json", StringComparison.OrdinalIgnoreCase))
        {
            return RespostaDaApi.Falha<T>(mensagemPadrao);
        }

        try
        {
            ValidationProblemDetails? problema =
                await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>(OpcoesJsonDaApi.Padrao, cancellationToken);

            return RespostaDaApi.Falha<T>(problema?.Title ?? mensagemPadrao, problema?.Errors.AsReadOnly());
        }
        catch (JsonException)
        {
            return RespostaDaApi.Falha<T>(mensagemPadrao);
        }
    }
}
