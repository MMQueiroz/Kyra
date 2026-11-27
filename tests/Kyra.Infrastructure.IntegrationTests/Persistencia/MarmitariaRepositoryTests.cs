using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;
using Kyra.Infrastructure.Persistencia;
using Kyra.Infrastructure.Persistencia.Repositorios;

namespace Kyra.Infrastructure.IntegrationTests.Persistencia;

public class MarmitariaRepositoryTests : IClassFixture<BancoDeTesteFixture>
{
    private readonly BancoDeTesteFixture _banco;

    public MarmitariaRepositoryTests(BancoDeTesteFixture banco)
    {
        _banco = banco;
    }

    [Fact]
    public async Task AdicionarAsync_MarmitariaCompleta_GravaERecuperaTodosOsCampos()
    {
        Marmitaria original = Criar("12345678000195", DadosCompletos("Marmitas da Ana"));

        await GravarAsync(original);

        await using KyraDbContext contexto = _banco.CriarContexto();
        Marmitaria? lida = await new MarmitariaRepository(contexto).ObterPorIdAsync(original.Id, CancellationToken.None);
        lida.Should().BeEquivalentTo(original);
    }

    [Fact]
    public async Task AdicionarAsync_SemCamposOpcionais_GravaNulos()
    {
        Marmitaria original = Criar("98765432000198", DadosCompletos("Sem Opcionais") with
        {
            Contato = null,
            Localizacao = null,
            JanelaRecebimento = null,
        });

        await GravarAsync(original);

        await using KyraDbContext contexto = _banco.CriarContexto();
        Marmitaria? lida = await new MarmitariaRepository(contexto).ObterPorIdAsync(original.Id, CancellationToken.None);
        lida.Should().BeEquivalentTo(original);
    }

    [Fact]
    public async Task ExisteComCnpjAsync_CnpjGravado_RetornaVerdadeiro()
    {
        Marmitaria marmitaria = Criar("A1B2C3D4000193", DadosCompletos("Alfanumérica"));
        await GravarAsync(marmitaria);

        await using KyraDbContext contexto = _banco.CriarContexto();
        bool existe = await new MarmitariaRepository(contexto).ExisteComCnpjAsync(marmitaria.Cnpj, CancellationToken.None);

        existe.Should().BeTrue();
    }

    [Fact]
    public async Task ExisteComCnpjAsync_CnpjNaoGravado_RetornaFalso()
    {
        await using KyraDbContext contexto = _banco.CriarContexto();

        bool existe = await new MarmitariaRepository(contexto)
            .ExisteComCnpjAsync(Cnpj.Criar("11144477700061"), CancellationToken.None);

        existe.Should().BeFalse();
    }

    [Fact]
    public async Task SalvarAlteracoesAsync_MarmitariaAtualizada_GravaNovosDados()
    {
        Marmitaria marmitaria = Criar("45678912000155", DadosCompletos("Antes"));
        await GravarAsync(marmitaria);

        await using (KyraDbContext contexto = _banco.CriarContexto())
        {
            Marmitaria? gravada = await new MarmitariaRepository(contexto).ObterPorIdAsync(marmitaria.Id, CancellationToken.None);
            gravada?.Atualizar(DadosCompletos("Depois") with { DiasEntregaPotes = new HashSet<DayOfWeek> { DayOfWeek.Friday } });
            await contexto.SalvarAlteracoesAsync(CancellationToken.None);
        }

        await using KyraDbContext leitura = _banco.CriarContexto();
        Marmitaria? lida = await new MarmitariaRepository(leitura).ObterPorIdAsync(marmitaria.Id, CancellationToken.None);
        lida?.NomeFantasia.Should().Be("Depois");
        lida?.DiasEntregaPotes.Should().BeEquivalentTo([DayOfWeek.Friday]);
    }

    [Fact]
    public async Task ListarAsync_VariasMarmitarias_OrdenaPorNomeFantasia()
    {
        await GravarAsync(Criar("24681357000140", DadosCompletos("ZZ Última")));

        await using KyraDbContext contexto = _banco.CriarContexto();
        IReadOnlyList<Marmitaria> marmitarias = await new MarmitariaRepository(contexto).ListarAsync(CancellationToken.None);

        marmitarias.Select(marmitaria => marmitaria.NomeFantasia).Should().BeInAscendingOrder();
    }

    private static Marmitaria Criar(string cnpj, DadosMarmitaria dados) => new(Guid.NewGuid(), Cnpj.Criar(cnpj), dados);

    private static DadosMarmitaria DadosCompletos(string nomeFantasia)
    {
        return new DadosMarmitaria
        {
            NomeFantasia = nomeFantasia,
            RazaoSocial = "Ana Alimentos LTDA",
            Contato = new Contato("Ana", "51 99999-0000", "ana@exemplo.com"),
            Endereco = "Rua X, 100 - Porto Alegre - RS",
            Localizacao = new Coordenada(-30.0346, -51.2177),
            TipoVenda = TipoVenda.Corporativo,
            PrecoMedioMarmita = Dinheiro.DeReais(25.90m),
            CustoEmbalagemAtual = Dinheiro.DeReais(0.8525m),
            DiasEntregaPotes = new HashSet<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Thursday, DayOfWeek.Saturday },
            JanelaRecebimento = new JanelaHorario(new TimeOnly(8, 0), new TimeOnly(11, 30)),
        };
    }

    private async Task GravarAsync(Marmitaria marmitaria)
    {
        await using KyraDbContext contexto = _banco.CriarContexto();
        await new MarmitariaRepository(contexto).AdicionarAsync(marmitaria, CancellationToken.None);
        await contexto.SalvarAlteracoesAsync(CancellationToken.None);
    }
}
