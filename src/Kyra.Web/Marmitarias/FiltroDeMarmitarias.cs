using Kyra.Web.Api.Modelos;

namespace Kyra.Web.Marmitarias;

/// <summary>
/// Busca da listagem: por nome fantasia ou CNPJ (com ou sem máscara).
/// </summary>
public static class FiltroDeMarmitarias
{
    public static bool Corresponde(MarmitariaResumo marmitaria, string? busca)
    {
        ArgumentNullException.ThrowIfNull(marmitaria);

        if (string.IsNullOrWhiteSpace(busca))
        {
            return true;
        }

        string termo = busca.Trim();

        return marmitaria.NomeFantasia.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || SomenteCaracteresDoCnpj(marmitaria.Cnpj).Contains(SomenteCaracteresDoCnpj(termo), StringComparison.OrdinalIgnoreCase);
    }

    private static string SomenteCaracteresDoCnpj(string texto) => string.Concat(texto.Where(char.IsAsciiLetterOrDigit));
}
