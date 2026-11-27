using Kyra.Domain.Cadastros;
using Kyra.Domain.Custos;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Tests.Custos;

/// <summary>
/// Cenário com números redondos, calculado à mão, usado como referência nos testes do motor de custo.
///
/// Volume:     consumo 10 + 20 + 30 = 60/semana × 4 semanas = 240 marmitas/mês; pool = 60 × 2,5 = 150 potes.
/// Logística:  40 km/dia × 20 dias = 800 km; 4 h/dia × 20 = 80 h.
///             energia 800 ÷ 40 km/L × R$ 6,00 = R$ 120; manutenção 800 × R$ 0,20 = R$ 160;
///             motorista CLT 2.000 × 1,8 + 400 = R$ 4.000; veículo fixo (15.000 − 3.000) ÷ 60 + 1.920 ÷ 12 = R$ 360.
///             total R$ 4.640; ocupação 80 ÷ 176 = 45,45%.
/// Lavagem:    240 ÷ 20 = 12 ciclos; 12 ÷ 30 = 0,4 h; insumos por ciclo 0,003 m³ × 10 + 0,5 kWh × 1 + 0,47 = R$ 1,00;
///             insumos R$ 12; operador R$ 1.500; equipamento 12.000 ÷ 60 + 50 = R$ 250; total R$ 1.762.
/// Potes:      ciclos efetivos 1 ÷ (0,01 + 1/100) = 50; reposição 240 × 10 ÷ 50 = R$ 48; investimento 150 × 10 = R$ 1.500.
/// Fixos:      R$ 1.000 + R$ 238 = R$ 1.238.
/// Resultado:  operacional R$ 7.688; reserva 5% = R$ 384,40; total R$ 8.072,40; custo/marmita R$ 33,635;
///             preço 33,635 ÷ (1 − 0,25 − 0,06) = R$ 48,7464; lucro 48,7464 × 240 × 0,25 = R$ 2.924,78;
///             payback 1.500 ÷ 2.924,78 = 0,5129 mês.
/// </summary>
internal static class CenarioDeReferencia
{
    public static ParametrosCenario Parametros(double horasLavagemPorDia = 8)
    {
        return new ParametrosCenario
        {
            SemanasPorMes = 4,
            DiasOperacaoSemana = 5,
            AliquotaImpostos = Percentual.DePorcentagem(6),
            TarifaAguaPorMetroCubico = Dinheiro.DeReais(10m),
            TarifaEnergiaPorKWh = Dinheiro.DeReais(1m),
            HorasLavagemPorDia = horasLavagemPorDia,
        };
    }

    public static Pote Pote(Dinheiro? valorCaucao = null)
    {
        return new Pote
        {
            Descricao = "PP 750 ml com tampa",
            PrecoUnitario = Dinheiro.DeReais(10m),
            VidaUtilCiclos = 100,
            TaxaPerdaPorCiclo = Percentual.DePorcentagem(1),
            FatorGiro = 2.5,
            ValorCaucao = valorCaucao,
        };
    }

    public static Veiculo Veiculo()
    {
        return new Veiculo
        {
            Descricao = "Moto 160cc com baú",
            CapacidadePotes = 60,
            TipoEnergia = TipoEnergia.Gasolina,
            RendimentoKmPorUnidade = 40,
            PrecoEnergiaPorUnidade = Dinheiro.DeReais(6m),
            ManutencaoPorKm = Dinheiro.DeReais(0.20m),
            Depreciacao = new Depreciacao(Dinheiro.DeReais(15_000m), Dinheiro.DeReais(3_000m), 5),
            SeguroAnual = Dinheiro.DeReais(1_200m),
            IpvaAnual = Dinheiro.DeReais(600m),
            LicenciamentoAnual = Dinheiro.DeReais(120m),
            VelocidadeMediaUrbanaKmH = 25,
        };
    }

    public static MembroEquipe MotoristaClt()
    {
        return new MembroEquipe
        {
            Funcao = FuncaoEquipe.Motorista,
            TipoContratacao = TipoContratacao.Clt,
            SalarioOuValor = Dinheiro.DeReais(2_000m),
            Encargos = Percentual.DePorcentagem(80),
            BeneficiosMensais = Dinheiro.DeReais(400m),
            HorasMes = 176,
        };
    }

    public static MembroEquipe MotoristaPj()
    {
        return new MembroEquipe
        {
            Funcao = FuncaoEquipe.Motorista,
            TipoContratacao = TipoContratacao.Pj,
            SalarioOuValor = Dinheiro.DeReais(4_400m),
            HorasMes = 176,
        };
    }

    public static MembroEquipe OperadorLavagem()
    {
        return new MembroEquipe
        {
            Funcao = FuncaoEquipe.OperadorLavagem,
            TipoContratacao = TipoContratacao.Clt,
            SalarioOuValor = Dinheiro.DeReais(1_500m),
            HorasMes = 176,
        };
    }

    public static EquipamentoLavagem Equipamento()
    {
        return new EquipamentoLavagem
        {
            Descricao = "Lava-louças de capota",
            PotesPorCiclo = 20,
            CiclosPorHora = 30,
            AguaPorCicloLitros = 3,
            EnergiaPorCicloKWh = 0.5,
            ProdutosQuimicosPorCiclo = Dinheiro.DeReais(0.47m),
            Depreciacao = new Depreciacao(Dinheiro.DeReais(12_000m), Dinheiro.Zero, 5),
            ManutencaoMensal = Dinheiro.DeReais(50m),
        };
    }

    public static ClienteFinal Cliente(int consumoSemanal, Coordenada? localizacao)
    {
        return new ClienteFinal
        {
            MarmitariaId = Guid.NewGuid(),
            Identificador = $"Cliente {consumoSemanal}",
            Tipo = TipoClienteFinal.PessoaFisica,
            Endereco = "Rua X, 100 - Porto Alegre - RS",
            Localizacao = localizacao,
            ConsumoMedioSemanal = consumoSemanal,
            FrequenciaColeta = FrequenciaColeta.Semanal,
            DiasPreferidosColeta = new HashSet<DayOfWeek> { DayOfWeek.Monday },
        };
    }

    public static IReadOnlyCollection<ClienteFinal> Clientes()
    {
        Coordenada portoAlegre = new(-30.03, -51.23);

        return [Cliente(10, portoAlegre), Cliente(20, portoAlegre), Cliente(30, portoAlegre)];
    }

    public static IReadOnlyCollection<CustoFixo> CustosFixos()
    {
        return
        [
            new CustoFixo { Descricao = "Aluguel", ValorMensal = Dinheiro.DeReais(1_000m), CentroCusto = CentroCusto.Lavagem },
            new CustoFixo { Descricao = "Contador e internet", ValorMensal = Dinheiro.DeReais(238m), CentroCusto = CentroCusto.Administrativo },
        ];
    }

    public static ResumoRotas Rotas(double horasPorDia = 4)
    {
        return new ResumoRotas(Distancia.DeQuilometros(40), Duracao.DeHoras(horasPorDia));
    }

    public static EntradaCalculoCenario Entrada()
    {
        return new EntradaCalculoCenario
        {
            Clientes = Clientes(),
            Veiculo = Veiculo(),
            Motorista = MotoristaClt(),
            OperadoresLavagem = [OperadorLavagem()],
            EquipamentoLavagem = Equipamento(),
            Pote = Pote(),
            CustosFixos = CustosFixos(),
            Rotas = Rotas(),
            Parametros = Parametros(),
        };
    }
}
