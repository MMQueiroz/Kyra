namespace Kyra.Domain.Custos;

/// <summary>
/// Situação que o cálculo de custo sinaliza para o usuário revisar.
/// </summary>
public enum TipoAlerta
{
    /// <summary>
    /// As horas de rota no mês superam as horas disponíveis do motorista.
    /// </summary>
    MotoristaAcimaDaCapacidade,

    /// <summary>
    /// As horas de máquina no mês superam a capacidade da lavagem (precisa de 2ª máquina ou 2º turno).
    /// </summary>
    LavagemAcimaDaCapacidade,

    /// <summary>
    /// Há clientes sem localização, que ficam fora da roteirização (RN01).
    /// </summary>
    ClientesSemLocalizacao,
}
