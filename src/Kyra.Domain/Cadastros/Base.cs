using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Local da lavagem e garagem dos veículos. Ponto de início e fim das rotas.
/// </summary>
/// <remarks>Especificação, seção 5.1.</remarks>
public sealed class Base
{
    private readonly string _nome = string.Empty;
    private readonly string _endereco = string.Empty;

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Obtém o nome.
    /// </summary>
    public required string Nome
    {
        get => _nome;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _nome = value;
        }
    }

    /// <summary>
    /// Obtém o endereço.
    /// </summary>
    public required string Endereco
    {
        get => _endereco;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _endereco = value;
        }
    }

    /// <summary>
    /// Obtém a localização geocodificada.
    /// </summary>
    public required Coordenada Localizacao { get; init; }

    /// <summary>
    /// Obtém a janela diária de operação.
    /// </summary>
    public required JanelaHorario HorarioOperacao { get; init; }
}
