namespace Kyra.Domain.Cadastros;

/// <summary>
/// Modelo de venda da marmitaria.
/// </summary>
public enum TipoVenda
{
    /// <summary>
    /// Planos recorrentes de assinatura.
    /// </summary>
    Assinatura,

    /// <summary>
    /// Kits vendidos avulsos.
    /// </summary>
    KitAvulso,

    /// <summary>
    /// Fornecimento para empresas.
    /// </summary>
    Corporativo,

    /// <summary>
    /// Combinação dos modelos anteriores.
    /// </summary>
    Misto,
}
