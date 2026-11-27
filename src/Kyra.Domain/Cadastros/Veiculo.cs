using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Veículo usado nas rotas de coleta e entrega.
/// </summary>
/// <remarks>Especificação, seção 5.4.</remarks>
public sealed class Veiculo
{
    private const int MesesPorAno = 12;

    private readonly string _descricao = string.Empty;
    private readonly int _capacidadePotes;
    private readonly double _rendimentoKmPorUnidade;
    private readonly double _velocidadeMediaUrbanaKmH;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém a descrição (ex.: "Moto 160cc com baú", "Fiorino", "Bike elétrica de carga").
    /// </summary>
    public required string Descricao
    {
        get => _descricao;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _descricao = value;
        }
    }

    /// <summary>
    /// Obtém a capacidade, em potes sujos por viagem.
    /// </summary>
    public required int CapacidadePotes
    {
        get => _capacidadePotes;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _capacidadePotes = value;
        }
    }

    /// <summary>
    /// Obtém a fonte de energia.
    /// </summary>
    public required TipoEnergia TipoEnergia { get; init; }

    /// <summary>
    /// Obtém o rendimento: km por litro (combustível) ou km por kWh (elétrico).
    /// </summary>
    public required double RendimentoKmPorUnidade
    {
        get => _rendimentoKmPorUnidade;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _rendimentoKmPorUnidade = value;
        }
    }

    /// <summary>
    /// Obtém o preço da energia: R$/L (combustível) ou R$/kWh (elétrico).
    /// </summary>
    public required Dinheiro PrecoEnergiaPorUnidade { get; init; }

    /// <summary>
    /// Obtém o custo de manutenção por km (óleo, pneus, revisões).
    /// </summary>
    public required Dinheiro ManutencaoPorKm { get; init; }

    /// <summary>
    /// Obtém os dados de depreciação.
    /// </summary>
    public required Depreciacao Depreciacao { get; init; }

    /// <summary>
    /// Obtém o seguro anual.
    /// </summary>
    public Dinheiro SeguroAnual { get; init; }

    /// <summary>
    /// Obtém o IPVA anual.
    /// </summary>
    public Dinheiro IpvaAnual { get; init; }

    /// <summary>
    /// Obtém o licenciamento anual.
    /// </summary>
    public Dinheiro LicenciamentoAnual { get; init; }

    /// <summary>
    /// Obtém a velocidade média urbana, usada quando não há serviço de cálculo de tempo de rota.
    /// </summary>
    public required double VelocidadeMediaUrbanaKmH
    {
        get => _velocidadeMediaUrbanaKmH;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _velocidadeMediaUrbanaKmH = value;
        }
    }

    /// <summary>
    /// Obtém o custo fixo mensal: depreciação + (seguro + IPVA + licenciamento) ÷ 12.
    /// </summary>
    /// <remarks>Especificação, seção 7.2.</remarks>
    public Dinheiro CustoFixoMensal =>
        Depreciacao.CustoMensal + ((SeguroAnual + IpvaAnual + LicenciamentoAnual) / MesesPorAno);
}
