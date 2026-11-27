using Kyra.Web.Api;

namespace Kyra.Web.Tests.Api;

public class ErrosDeCampoDaApiTests
{
    private readonly ErrosDeCampoDaApi _erros = new(new Dictionary<string, string[]>
    {
        ["Cnpj"] = ["CNPJ inválido."],
        ["Dados.NomeFantasia"] = ["Obrigatório.", "Muito longo."],
    });

    [Fact]
    public void Mensagem_CampoComCaminho_EncontraPeloNomeFinal()
    {
        string? mensagem = _erros.Mensagem("NomeFantasia");

        mensagem.Should().Be("Obrigatório. Muito longo.");
    }

    [Fact]
    public void Mensagem_CampoNaRaiz_EncontraPeloNome()
    {
        string? mensagem = _erros.Mensagem("Cnpj");

        mensagem.Should().Be("CNPJ inválido.");
    }

    [Fact]
    public void PossuiErro_CampoSemErro_RetornaFalso()
    {
        bool possui = _erros.PossuiErro("Endereco");

        possui.Should().BeFalse();
    }
}
