using Kyra.Domain.ObjetosDeValor;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Kyra.Infrastructure.Persistencia.Conversores;

/// <summary>
/// Grava <see cref="Cnpj"/> como os 14 caracteres sem máscara.
/// </summary>
public sealed class CnpjConverter : ValueConverter<Cnpj, string>
{
    /// <summary>
    /// Cria uma instância de <see cref="CnpjConverter"/>.
    /// </summary>
    public CnpjConverter()
        : base(cnpj => cnpj.Valor, valor => Cnpj.Criar(valor))
    {
    }
}
