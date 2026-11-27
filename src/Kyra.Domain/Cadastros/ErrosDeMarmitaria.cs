using Kyra.Domain.ObjetosDeValor;
using Kyra.Domain.Resultados;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Falhas de negócio esperadas no cadastro de marmitarias.
/// </summary>
public static class ErrosDeMarmitaria
{
    /// <summary>
    /// Cria a falha de marmitaria não encontrada.
    /// </summary>
    /// <param name="id">Identificador procurado.</param>
    /// <returns>A falha.</returns>
    public static Error NaoEncontrada(Guid id) =>
        new(TipoErro.NaoEncontrado, "Marmitaria.NaoEncontrada", $"Marmitaria {id} não encontrada.");

    /// <summary>
    /// Cria a falha de CNPJ já cadastrado.
    /// </summary>
    /// <param name="cnpj">CNPJ duplicado.</param>
    /// <returns>A falha.</returns>
    public static Error CnpjJaCadastrado(Cnpj cnpj) =>
        new(TipoErro.Conflito, "Marmitaria.CnpjJaCadastrado", $"Já existe uma marmitaria com o CNPJ {cnpj.Formatado}.");
}
