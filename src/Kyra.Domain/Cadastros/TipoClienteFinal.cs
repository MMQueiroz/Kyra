namespace Kyra.Domain.Cadastros;

/// <summary>
/// Tipo do cliente final (ponto de coleta).
/// </summary>
public enum TipoClienteFinal
{
    /// <summary>
    /// Residência de pessoa física.
    /// </summary>
    PessoaFisica,

    /// <summary>
    /// Empresa.
    /// </summary>
    Empresa,

    /// <summary>
    /// Condomínio, normalmente com portaria.
    /// </summary>
    Condominio,
}
