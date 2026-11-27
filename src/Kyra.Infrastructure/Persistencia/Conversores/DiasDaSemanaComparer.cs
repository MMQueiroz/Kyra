using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Kyra.Infrastructure.Persistencia.Conversores;

/// <summary>
/// Compara conjuntos de dias da semana pelo conteúdo, para o EF detectar alterações.
/// </summary>
public sealed class DiasDaSemanaComparer : ValueComparer<IReadOnlySet<DayOfWeek>>
{
    /// <summary>
    /// Cria uma instância de <see cref="DiasDaSemanaComparer"/>.
    /// </summary>
    public DiasDaSemanaComparer()
        : base(
            (esquerda, direita) => esquerda != null && direita != null && esquerda.SetEquals(direita),
            dias => DiasDaSemanaConverter.ParaMascara(dias),
            dias => dias.ToHashSet())
    {
    }
}
