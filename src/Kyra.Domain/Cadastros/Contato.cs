namespace Kyra.Domain.Cadastros;

/// <summary>
/// Pessoa de contato de uma marmitaria.
/// </summary>
/// <param name="Nome">Nome do contato.</param>
/// <param name="Telefone">Telefone.</param>
/// <param name="Email">E-mail.</param>
public sealed record Contato(string Nome, string Telefone, string Email);
