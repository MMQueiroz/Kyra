using Kyra.Web.Api.Modelos;
using Kyra.Web.Components.Mapa;

namespace Kyra.Web.Marmitarias;

/// <summary>
/// Estado editável do formulário de marmitaria, ligado aos campos da tela.
/// É mutável por necessidade do data binding; a validação fica com a API.
/// </summary>
public sealed class MarmitariaFormulario
{
    public string Cnpj { get; set; } = string.Empty;

    public string NomeFantasia { get; set; } = string.Empty;

    public string RazaoSocial { get; set; } = string.Empty;

    public string ContatoNome { get; set; } = string.Empty;

    public string ContatoTelefone { get; set; } = string.Empty;

    public string ContatoEmail { get; set; } = string.Empty;

    public string Endereco { get; set; } = string.Empty;

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public TipoVenda TipoVenda { get; set; } = TipoVenda.Assinatura;

    public decimal PrecoMedioMarmitaReais { get; set; }

    public decimal CustoEmbalagemAtualReais { get; set; }

    public IReadOnlyCollection<DayOfWeek> DiasEntregaPotes { get; set; } = [];

    public TimeSpan? JanelaRecebimentoInicio { get; set; }

    public TimeSpan? JanelaRecebimentoFim { get; set; }

    public bool Ativa { get; set; } = true;

    public static MarmitariaFormulario DeDetalhe(MarmitariaDetalhe detalhe)
    {
        ArgumentNullException.ThrowIfNull(detalhe);

        return new MarmitariaFormulario
        {
            Cnpj = detalhe.Cnpj,
            NomeFantasia = detalhe.NomeFantasia,
            RazaoSocial = detalhe.RazaoSocial,
            ContatoNome = detalhe.ContatoNome,
            ContatoTelefone = detalhe.ContatoTelefone,
            ContatoEmail = detalhe.ContatoEmail,
            Endereco = detalhe.Endereco,
            Latitude = detalhe.Latitude,
            Longitude = detalhe.Longitude,
            TipoVenda = detalhe.TipoVenda,
            PrecoMedioMarmitaReais = detalhe.PrecoMedioMarmitaReais,
            CustoEmbalagemAtualReais = detalhe.CustoEmbalagemAtualReais,
            DiasEntregaPotes = [.. detalhe.DiasEntregaPotes],
            JanelaRecebimentoInicio = detalhe.JanelaRecebimentoInicio?.ToTimeSpan(),
            JanelaRecebimentoFim = detalhe.JanelaRecebimentoFim?.ToTimeSpan(),
            Ativa = detalhe.Ativa,
        };
    }

    public CriarMarmitariaRequisicao ParaCriacao() => new(Cnpj, ParaDados());

    public DadosMarmitariaRequisicao ParaDados()
    {
        return new DadosMarmitariaRequisicao
        {
            NomeFantasia = NomeFantasia,
            RazaoSocial = RazaoSocial,
            ContatoNome = ContatoNome,
            ContatoTelefone = ContatoTelefone,
            ContatoEmail = ContatoEmail,
            Endereco = Endereco,
            Latitude = Latitude,
            Longitude = Longitude,
            TipoVenda = TipoVenda,
            PrecoMedioMarmitaReais = PrecoMedioMarmitaReais,
            CustoEmbalagemAtualReais = CustoEmbalagemAtualReais,
            DiasEntregaPotes = [.. DiasEntregaPotes.Order()],
            JanelaRecebimentoInicio = ParaHorario(JanelaRecebimentoInicio),
            JanelaRecebimentoFim = ParaHorario(JanelaRecebimentoFim),
            Ativa = Ativa,
        };
    }

    public void DefinirLocalizacao(PosicaoNoMapa posicao)
    {
        ArgumentNullException.ThrowIfNull(posicao);

        Latitude = posicao.Latitude;
        Longitude = posicao.Longitude;
    }

    public IReadOnlyList<MarcadorDoMapa> MarcadorDaLocalizacao()
    {
        if (Latitude is not { } latitude || Longitude is not { } longitude)
        {
            return [];
        }

        string titulo = string.IsNullOrWhiteSpace(NomeFantasia) ? "Nova marmitaria" : NomeFantasia;

        return [new MarcadorDoMapa(latitude, longitude, titulo)];
    }

    private static TimeOnly? ParaHorario(TimeSpan? horario) => horario is { } valor ? TimeOnly.FromTimeSpan(valor) : null;
}
