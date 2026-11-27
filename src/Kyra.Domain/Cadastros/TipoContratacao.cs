namespace Kyra.Domain.Cadastros;

/// <summary>
/// Forma de contratação de um membro da equipe.
/// </summary>
public enum TipoContratacao
{
    /// <summary>
    /// Empregado CLT com salário mensal fixo.
    /// </summary>
    Clt,

    /// <summary>
    /// Prestador pessoa jurídica.
    /// </summary>
    Pj,

    /// <summary>
    /// Pagamento por diária.
    /// </summary>
    Diaria,
}
