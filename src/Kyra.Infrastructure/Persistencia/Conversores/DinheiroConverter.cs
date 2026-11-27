using Kyra.Domain.ObjetosDeValor;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Kyra.Infrastructure.Persistencia.Conversores;

/// <summary>
/// Grava <see cref="Dinheiro"/> como valor em reais.
/// </summary>
public sealed class DinheiroConverter : ValueConverter<Dinheiro, decimal>
{
    /// <summary>
    /// Cria uma instância de <see cref="DinheiroConverter"/>.
    /// </summary>
    public DinheiroConverter()
        : base(dinheiro => dinheiro.Reais, reais => Dinheiro.DeReais(reais))
    {
    }
}
