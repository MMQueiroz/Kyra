namespace Kyra.Domain.ObjetosDeValor;

/// <summary>
/// CNPJ válido, armazenado sem máscara e em maiúsculas. Aceita o formato numérico e o
/// alfanumérico (12 primeiros caracteres em [0-9A-Z], 2 dígitos verificadores numéricos).
/// </summary>
/// <remarks>
/// Dígitos verificadores pelo módulo 11, com o valor de cada caractere igual ao código ASCII − 48
/// (Receita Federal, IN RFB nº 2.229/2024, CNPJ alfanumérico a partir de julho de 2026).
/// </remarks>
public readonly record struct Cnpj
{
    private const int Tamanho = 14;
    private const int TamanhoBase = 12;
    private const int ValorAsciiDoZero = 48;
    private const int Modulo = 11;
    private const int RestoLimiteParaDigitoZero = 2;

    private static readonly int[] _pesosPrimeiroDigito = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] _pesosSegundoDigito = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    private readonly string? _valor;

    private Cnpj(string valor)
    {
        _valor = valor;
    }

    /// <summary>
    /// Obtém os 14 caracteres, sem máscara.
    /// </summary>
    public string Valor => _valor ?? string.Empty;

    /// <summary>
    /// Obtém o CNPJ com máscara (00.000.000/0000-00).
    /// </summary>
    public string Formatado => Valor.Length == Tamanho
        ? $"{Valor[..2]}.{Valor[2..5]}.{Valor[5..8]}/{Valor[8..12]}-{Valor[12..]}"
        : Valor;

    /// <summary>
    /// Verifica se o texto é um CNPJ válido, com ou sem máscara.
    /// </summary>
    /// <param name="texto">Texto a verificar.</param>
    /// <returns><see langword="true"/> se for válido.</returns>
    public static bool EhValido(string? texto)
    {
        if (texto is null)
        {
            return false;
        }

        string normalizado = Normalizar(texto);

        return TemFormatoValido(normalizado) && TemDigitosVerificadoresCorretos(normalizado);
    }

    /// <summary>
    /// Cria um CNPJ a partir de um texto, com ou sem máscara.
    /// </summary>
    /// <param name="texto">Texto do CNPJ.</param>
    /// <returns>O CNPJ.</returns>
    /// <exception cref="ArgumentException">Quando o texto não é um CNPJ válido.</exception>
    public static Cnpj Criar(string texto)
    {
        if (!EhValido(texto))
        {
            throw new ArgumentException("CNPJ inválido.", nameof(texto));
        }

        return new Cnpj(Normalizar(texto));
    }

    /// <inheritdoc />
    public override string ToString() => Formatado;

    private static string Normalizar(string texto)
    {
        return string.Concat(texto.Where(caractere => caractere is not ('.' or '/' or '-' or ' ')))
            .ToUpperInvariant();
    }

    private static bool TemFormatoValido(string normalizado)
    {
        return normalizado.Length == Tamanho
            && normalizado[..TamanhoBase].All(caractere => char.IsAsciiDigit(caractere) || char.IsAsciiLetterUpper(caractere))
            && normalizado[TamanhoBase..].All(char.IsAsciiDigit)
            && normalizado.Distinct().Skip(1).Any();
    }

    private static bool TemDigitosVerificadoresCorretos(string normalizado)
    {
        char primeiro = CalcularDigito(normalizado[..TamanhoBase], _pesosPrimeiroDigito);
        char segundo = CalcularDigito(normalizado[..(TamanhoBase + 1)], _pesosSegundoDigito);

        return normalizado[TamanhoBase] == primeiro && normalizado[TamanhoBase + 1] == segundo;
    }

    private static char CalcularDigito(string caracteres, int[] pesos)
    {
        int soma = caracteres.Select((caractere, indice) => (caractere - ValorAsciiDoZero) * pesos[indice]).Sum();
        int resto = soma % Modulo;
        int digito = resto < RestoLimiteParaDigitoZero ? 0 : Modulo - resto;

        return (char)('0' + digito);
    }
}
