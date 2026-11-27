using Kyra.Application.Features.Marmitarias;
using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Application.Tests.Features.Marmitarias;

internal static class MarmitariaDeTeste
{
    public const string CnpjValido = "11.222.333/0001-81";

    public static DadosMarmitariaInput Entrada(string nomeFantasia = "Marmitas da Ana")
    {
        return new DadosMarmitariaInput
        {
            NomeFantasia = nomeFantasia,
            Endereco = "Rua X, 100 - Porto Alegre - RS",
            TipoVenda = TipoVenda.Assinatura,
            PrecoMedioMarmitaReais = 25.90m,
            CustoEmbalagemAtualReais = 0.85m,
            DiasEntregaPotes = [DayOfWeek.Monday, DayOfWeek.Thursday],
        };
    }

    public static Marmitaria Entidade()
    {
        return new Marmitaria(Guid.NewGuid(), Cnpj.Criar(CnpjValido), MapeadorDeMarmitaria.ParaDados(Entrada()));
    }
}
