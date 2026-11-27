using Kyra.Web.Api.Modelos;

namespace Kyra.Web.Tests;

internal static class MarmitariaDeTeste
{
    public const string UrlBase = "http://api.teste/";

    public static MarmitariaDetalhe Detalhe()
    {
        return new MarmitariaDetalhe
        {
            Id = Guid.NewGuid(),
            Cnpj = "11.222.333/0001-81",
            NomeFantasia = "Marmitas da Ana",
            RazaoSocial = "Ana Alimentos LTDA",
            ContatoNome = "Ana",
            ContatoTelefone = "51 99999-0000",
            ContatoEmail = "ana@exemplo.com",
            Endereco = "Rua X, 100 - Porto Alegre - RS",
            Latitude = -30.03,
            Longitude = -51.23,
            TipoVenda = TipoVenda.KitAvulso,
            PrecoMedioMarmitaReais = 25.90m,
            CustoEmbalagemAtualReais = 0.85m,
            DiasEntregaPotes = [DayOfWeek.Monday, DayOfWeek.Thursday],
            JanelaRecebimentoInicio = new TimeOnly(8, 0),
            JanelaRecebimentoFim = new TimeOnly(11, 30),
            Ativa = true,
        };
    }

    public static MarmitariaResumo Resumo(string nomeFantasia, string cnpj, double? latitude = null, double? longitude = null)
    {
        return new MarmitariaResumo
        {
            Id = Guid.NewGuid(),
            NomeFantasia = nomeFantasia,
            Cnpj = cnpj,
            Endereco = "Rua X, 100",
            Latitude = latitude,
            Longitude = longitude,
            Ativa = true,
        };
    }
}
