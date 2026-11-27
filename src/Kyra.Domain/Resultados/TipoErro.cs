namespace Kyra.Domain.Resultados;

/// <summary>
/// Natureza de uma falha de negócio; define como ela é apresentada (ex.: código HTTP).
/// </summary>
public enum TipoErro
{
    /// <summary>
    /// Dados de entrada inválidos.
    /// </summary>
    Validacao,

    /// <summary>
    /// O recurso pedido não existe.
    /// </summary>
    NaoEncontrado,

    /// <summary>
    /// A operação conflita com o estado atual (ex.: registro duplicado).
    /// </summary>
    Conflito,
}
