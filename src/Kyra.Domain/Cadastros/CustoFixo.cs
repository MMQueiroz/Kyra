using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Custo fixo mensal genérico (aluguel, internet, contador, alvará etc.).
/// </summary>
/// <remarks>Especificação, seção 5.8.</remarks>
public sealed class CustoFixo
{
    private readonly string _descricao = string.Empty;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém a descrição.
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
    /// Obtém o valor mensal.
    /// </summary>
    public required Dinheiro ValorMensal { get; init; }

    /// <summary>
    /// Obtém o centro de custo.
    /// </summary>
    public required CentroCusto CentroCusto { get; init; }
}
