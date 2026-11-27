namespace Kyra.Domain.Resultados;

/// <summary>
/// Falha de negócio esperada, devolvida dentro de um <see cref="Result{T}"/>.
/// </summary>
/// <param name="Codigo">Código estável, para tratamento programático (ex.: "Cenario.SemConsumo").</param>
/// <param name="Mensagem">Descrição legível para o usuário.</param>
public sealed record Error(string Codigo, string Mensagem);
