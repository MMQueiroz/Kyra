namespace Kyra.Domain.Custos;

/// <summary>
/// Aviso produzido pelo cálculo de custo.
/// </summary>
/// <param name="Tipo">Tipo do alerta.</param>
/// <param name="Mensagem">Descrição legível, com os números que motivaram o alerta.</param>
public sealed record Alerta(TipoAlerta Tipo, string Mensagem);
