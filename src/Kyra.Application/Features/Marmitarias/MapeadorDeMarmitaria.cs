using Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;
using Kyra.Application.Features.Marmitarias.Queries.ObterMarmitariaPorId;
using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Application.Features.Marmitarias;

/// <summary>
/// Converte entre os tipos de entrada/saída da API e o domínio de marmitarias.
/// </summary>
public static class MapeadorDeMarmitaria
{
    /// <summary>
    /// Converte a entrada já validada em dados de domínio.
    /// </summary>
    /// <param name="entrada">Dados de entrada.</param>
    /// <returns>Os dados de domínio.</returns>
    public static DadosMarmitaria ParaDados(DadosMarmitariaInput entrada)
    {
        ArgumentNullException.ThrowIfNull(entrada);

        return new DadosMarmitaria
        {
            NomeFantasia = entrada.NomeFantasia,
            RazaoSocial = entrada.RazaoSocial.Trim(),
            Contato = string.IsNullOrWhiteSpace(entrada.ContatoNome)
                ? null
                : new Contato(entrada.ContatoNome.Trim(), entrada.ContatoTelefone.Trim(), entrada.ContatoEmail.Trim()),
            Endereco = entrada.Endereco,
            Localizacao = entrada is { Latitude: { } latitude, Longitude: { } longitude }
                ? new Coordenada(latitude, longitude)
                : null,
            TipoVenda = entrada.TipoVenda,
            PrecoMedioMarmita = Dinheiro.DeReais(entrada.PrecoMedioMarmitaReais),
            CustoEmbalagemAtual = Dinheiro.DeReais(entrada.CustoEmbalagemAtualReais),
            DiasEntregaPotes = entrada.DiasEntregaPotes.ToHashSet(),
            JanelaRecebimento = entrada is { JanelaRecebimentoInicio: { } inicio, JanelaRecebimentoFim: { } fim }
                ? new JanelaHorario(inicio, fim)
                : null,
            Ativa = entrada.Ativa,
        };
    }

    /// <summary>
    /// Converte a entidade no DTO de detalhe.
    /// </summary>
    /// <param name="marmitaria">Marmitaria.</param>
    /// <returns>O DTO.</returns>
    public static MarmitariaDto ParaDto(Marmitaria marmitaria)
    {
        ArgumentNullException.ThrowIfNull(marmitaria);

        return new MarmitariaDto
        {
            Id = marmitaria.Id,
            Cnpj = marmitaria.Cnpj.Formatado,
            NomeFantasia = marmitaria.NomeFantasia,
            RazaoSocial = marmitaria.RazaoSocial,
            ContatoNome = marmitaria.Contato?.Nome ?? string.Empty,
            ContatoTelefone = marmitaria.Contato?.Telefone ?? string.Empty,
            ContatoEmail = marmitaria.Contato?.Email ?? string.Empty,
            Endereco = marmitaria.Endereco,
            Latitude = marmitaria.Localizacao?.Latitude,
            Longitude = marmitaria.Localizacao?.Longitude,
            TipoVenda = marmitaria.TipoVenda,
            PrecoMedioMarmitaReais = marmitaria.PrecoMedioMarmita.Reais,
            CustoEmbalagemAtualReais = marmitaria.CustoEmbalagemAtual.Reais,
            DiasEntregaPotes = [.. marmitaria.DiasEntregaPotes.Order()],
            JanelaRecebimentoInicio = marmitaria.JanelaRecebimento?.Inicio,
            JanelaRecebimentoFim = marmitaria.JanelaRecebimento?.Fim,
            Ativa = marmitaria.Ativa,
        };
    }

    /// <summary>
    /// Converte a entidade no DTO resumido da listagem.
    /// </summary>
    /// <param name="marmitaria">Marmitaria.</param>
    /// <returns>O DTO.</returns>
    public static MarmitariaResumoDto ParaResumo(Marmitaria marmitaria)
    {
        ArgumentNullException.ThrowIfNull(marmitaria);

        return new MarmitariaResumoDto
        {
            Id = marmitaria.Id,
            NomeFantasia = marmitaria.NomeFantasia,
            Cnpj = marmitaria.Cnpj.Formatado,
            Endereco = marmitaria.Endereco,
            Latitude = marmitaria.Localizacao?.Latitude,
            Longitude = marmitaria.Localizacao?.Longitude,
            Ativa = marmitaria.Ativa,
        };
    }
}
