using System.Globalization;
using Kyra.Web.Api.Modelos;

namespace Kyra.Web.Marmitarias;

/// <summary>
/// Textos exibidos na tela para os valores de marmitaria.
/// </summary>
public static class RotulosDeMarmitaria
{
    private static readonly CultureInfo _portugues = CultureInfo.GetCultureInfo("pt-BR");

    public static string DoTipoVenda(TipoVenda tipoVenda)
    {
        return tipoVenda switch
        {
            TipoVenda.Assinatura => "Assinatura",
            TipoVenda.KitAvulso => "Kit avulso",
            TipoVenda.Corporativo => "Corporativo",
            TipoVenda.Misto => "Misto",
            _ => tipoVenda.ToString(),
        };
    }

    public static string DoDiaDaSemana(DayOfWeek dia)
    {
        string nome = _portugues.DateTimeFormat.GetAbbreviatedDayName(dia).TrimEnd('.');

        return _portugues.TextInfo.ToTitleCase(nome);
    }
}
