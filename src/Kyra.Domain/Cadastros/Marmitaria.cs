using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Domain.Cadastros;

/// <summary>
/// Cliente B2B do serviço: recebe potes limpos e vende as marmitas.
/// </summary>
/// <remarks>Especificação, seção 5.2. O CNPJ identifica a marmitaria e não muda depois de criada.</remarks>
public sealed class Marmitaria
{
    /// <summary>
    /// Cria uma instância de <see cref="Marmitaria"/>.
    /// </summary>
    /// <param name="id">Identificador.</param>
    /// <param name="cnpj">CNPJ.</param>
    /// <param name="dados">Dados editáveis.</param>
    public Marmitaria(Guid id, Cnpj cnpj, DadosMarmitaria dados)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("O identificador não pode ser vazio.", nameof(id));
        }

        if (cnpj == default)
        {
            throw new ArgumentException("O CNPJ é obrigatório.", nameof(cnpj));
        }

        Id = id;
        Cnpj = cnpj;
        Aplicar(dados);
    }

    // Usado apenas pela persistência para reconstruir a entidade.
    private Marmitaria()
    {
    }

    /// <summary>
    /// Obtém o identificador.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Obtém o CNPJ.
    /// </summary>
    public Cnpj Cnpj { get; private set; }

    /// <summary>
    /// Obtém o nome fantasia.
    /// </summary>
    public string NomeFantasia { get; private set; } = string.Empty;

    /// <summary>
    /// Obtém a razão social.
    /// </summary>
    public string RazaoSocial { get; private set; } = string.Empty;

    /// <summary>
    /// Obtém o contato, se informado.
    /// </summary>
    public Contato? Contato { get; private set; }

    /// <summary>
    /// Obtém o endereço.
    /// </summary>
    public string Endereco { get; private set; } = string.Empty;

    /// <summary>
    /// Obtém a localização geocodificada, ou <see langword="null"/> se ainda não geocodificada.
    /// </summary>
    public Coordenada? Localizacao { get; private set; }

    /// <summary>
    /// Obtém o modelo de venda.
    /// </summary>
    public TipoVenda TipoVenda { get; private set; }

    /// <summary>
    /// Obtém o preço médio da marmita.
    /// </summary>
    public Dinheiro PrecoMedioMarmita { get; private set; }

    /// <summary>
    /// Obtém o custo por unidade da embalagem descartável usada hoje.
    /// </summary>
    public Dinheiro CustoEmbalagemAtual { get; private set; }

    /// <summary>
    /// Obtém os dias da semana em que recebe potes limpos.
    /// </summary>
    public IReadOnlySet<DayOfWeek> DiasEntregaPotes { get; private set; } = new HashSet<DayOfWeek>();

    /// <summary>
    /// Obtém a janela de recebimento, se houver.
    /// </summary>
    public JanelaHorario? JanelaRecebimento { get; private set; }

    /// <summary>
    /// Obtém um valor que indica se a marmitaria está ativa.
    /// </summary>
    public bool Ativa { get; private set; }

    /// <summary>
    /// Substitui os dados editáveis.
    /// </summary>
    /// <param name="dados">Novos dados.</param>
    public void Atualizar(DadosMarmitaria dados) => Aplicar(dados);

    private void Aplicar(DadosMarmitaria dados)
    {
        ArgumentNullException.ThrowIfNull(dados);

        NomeFantasia = dados.NomeFantasia;
        RazaoSocial = dados.RazaoSocial;
        Contato = dados.Contato;
        Endereco = dados.Endereco;
        Localizacao = dados.Localizacao;
        TipoVenda = dados.TipoVenda;
        PrecoMedioMarmita = dados.PrecoMedioMarmita;
        CustoEmbalagemAtual = dados.CustoEmbalagemAtual;
        DiasEntregaPotes = dados.DiasEntregaPotes;
        JanelaRecebimento = dados.JanelaRecebimento;
        Ativa = dados.Ativa;
    }
}
