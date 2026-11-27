using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.Cadastros;

internal static class MarmitariaDeTeste
{
    public static readonly Cnpj CnpjValido = Cnpj.Criar("11.222.333/0001-81");

    public static DadosMarmitaria Dados(string nomeFantasia = "Marmitas da Ana")
    {
        return new DadosMarmitaria
        {
            NomeFantasia = nomeFantasia,
            Endereco = "Rua X, 100 - Porto Alegre - RS",
            TipoVenda = TipoVenda.Assinatura,
            PrecoMedioMarmita = Dinheiro.DeReais(25.90m),
            CustoEmbalagemAtual = Dinheiro.DeReais(0.85m),
            DiasEntregaPotes = new HashSet<DayOfWeek> { DayOfWeek.Monday },
        };
    }
}
