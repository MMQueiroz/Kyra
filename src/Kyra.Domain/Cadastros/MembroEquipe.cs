using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Pessoa da equipe de operação.
/// </summary>
/// <remarks>Especificação, seção 5.5.</remarks>
public sealed class MembroEquipe
{
    private readonly double _horasMes;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém a função.
    /// </summary>
    public required FuncaoEquipe Funcao { get; init; }

    /// <summary>
    /// Obtém a forma de contratação.
    /// </summary>
    public required TipoContratacao TipoContratacao { get; init; }

    /// <summary>
    /// Obtém o salário (CLT) ou o valor mensal contratado (PJ, diárias).
    /// </summary>
    public required Dinheiro SalarioOuValor { get; init; }

    /// <summary>
    /// Obtém os encargos sobre o salário (CLT: tipicamente 70% a 100%).
    /// </summary>
    public Percentual Encargos { get; init; }

    /// <summary>
    /// Obtém os benefícios mensais (VT, VR etc.).
    /// </summary>
    public Dinheiro BeneficiosMensais { get; init; }

    /// <summary>
    /// Obtém as horas de trabalho disponíveis no mês.
    /// </summary>
    public required double HorasMes
    {
        get => _horasMes;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _horasMes = value;
        }
    }

    /// <summary>
    /// Obtém o custo mensal: salário × (1 + encargos) + benefícios.
    /// </summary>
    /// <remarks>Especificação, seção 5.5.</remarks>
    public Dinheiro CustoMensal => (SalarioOuValor * (1m + Encargos.Fracao)) + BeneficiosMensais;

    /// <summary>
    /// Obtém o custo por hora: custo mensal ÷ horas no mês.
    /// </summary>
    /// <remarks>Especificação, seção 5.5.</remarks>
    public Dinheiro CustoHora => CustoMensal / (decimal)HorasMes;

    /// <summary>
    /// Obtém um valor que indica se o custo é fixo no mês, independente das horas usadas (RN05).
    /// </summary>
    public bool PossuiCustoMensalFixo => TipoContratacao == TipoContratacao.Clt;
}
