using Kyra.Web.Api.Modelos;
using Kyra.Web.Components.Mapa;
using Kyra.Web.Marmitarias;

namespace Kyra.Web.Tests.Marmitarias;

public class MarmitariaFormularioTests
{
    [Fact]
    public void ParaDados_FormularioDeDetalhe_PreservaOsDados()
    {
        MarmitariaDetalhe detalhe = MarmitariaDeTeste.Detalhe();

        DadosMarmitariaRequisicao dados = MarmitariaFormulario.DeDetalhe(detalhe).ParaDados();

        dados.Should().BeEquivalentTo(detalhe, opcoes => opcoes.ExcludingMissingMembers());
    }

    [Fact]
    public void ParaCriacao_DiasForaDeOrdemEJanela_OrdenaDiasEConverteHorarios()
    {
        MarmitariaFormulario formulario = new()
        {
            Cnpj = "11.222.333/0001-81",
            DiasEntregaPotes = [DayOfWeek.Friday, DayOfWeek.Monday],
            JanelaRecebimentoInicio = new TimeSpan(8, 0, 0),
            JanelaRecebimentoFim = new TimeSpan(11, 30, 0),
        };

        CriarMarmitariaRequisicao requisicao = formulario.ParaCriacao();

        requisicao.Cnpj.Should().Be("11.222.333/0001-81");
        requisicao.Dados.DiasEntregaPotes.Should().Equal(DayOfWeek.Monday, DayOfWeek.Friday);
        requisicao.Dados.JanelaRecebimentoInicio.Should().Be(new TimeOnly(8, 0));
        requisicao.Dados.JanelaRecebimentoFim.Should().Be(new TimeOnly(11, 30));
    }

    [Fact]
    public void ParaDados_SemJanela_EnviaHorariosNulos()
    {
        DadosMarmitariaRequisicao dados = new MarmitariaFormulario().ParaDados();

        dados.JanelaRecebimentoInicio.Should().BeNull();
        dados.JanelaRecebimentoFim.Should().BeNull();
    }

    [Fact]
    public void DefinirLocalizacao_PosicaoClicada_PreencheCoordenadasEMarcador()
    {
        MarmitariaFormulario formulario = new() { NomeFantasia = "Marmitas da Ana" };

        formulario.DefinirLocalizacao(new PosicaoNoMapa(-30.03, -51.23));

        formulario.MarcadorDaLocalizacao().Should().Equal(new MarcadorDoMapa(-30.03, -51.23, "Marmitas da Ana"));
    }

    [Fact]
    public void MarcadorDaLocalizacao_SemCoordenadas_RetornaVazio()
    {
        IReadOnlyList<MarcadorDoMapa> marcadores = new MarmitariaFormulario().MarcadorDaLocalizacao();

        marcadores.Should().BeEmpty();
    }
}
