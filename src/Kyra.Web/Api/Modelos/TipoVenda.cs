namespace Kyra.Web.Api.Modelos;

/// <summary>
/// Modelo de venda da marmitaria, como trafega na API.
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
