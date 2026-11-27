namespace Kyra.Web.Api.Modelos;

/// <summary>
/// Cadastro de marmitaria enviado à API (POST api/marmitarias).
/// </summary>
public sealed record CriarMarmitariaRequisicao(string Cnpj, DadosMarmitariaRequisicao Dados);
