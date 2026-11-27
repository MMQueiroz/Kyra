using Kyra.Domain.Cadastros;
using Kyra.Infrastructure.Persistencia.Conversores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyra.Infrastructure.Persistencia.Configuracoes;

/// <summary>
/// Mapeamento da tabela de marmitarias.
/// </summary>
public sealed class MarmitariaConfiguration : IEntityTypeConfiguration<Marmitaria>
{
    private const int TamanhoCnpj = 14;
    private const int TamanhoMaximoNome = 150;
    private const int TamanhoMaximoRazaoSocial = 200;
    private const int TamanhoMaximoEndereco = 300;
    private const int TamanhoMaximoTelefone = 30;
    private const int TamanhoMaximoEmail = 200;
    private const int TamanhoMaximoEnum = 30;
    private const int PrecisaoDinheiro = 12;
    private const int CasasDecimaisDinheiro = 4;
    private const string TipoGeografiaPonto = "geography (point, 4326)";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Marmitaria> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("marmitarias");
        builder.HasKey(marmitaria => marmitaria.Id);
        builder.Property(marmitaria => marmitaria.Id).ValueGeneratedNever();

        builder.Property(marmitaria => marmitaria.Cnpj)
            .HasConversion<CnpjConverter>().HasMaxLength(TamanhoCnpj).IsFixedLength();
        builder.HasIndex(marmitaria => marmitaria.Cnpj).IsUnique();

        builder.Property(marmitaria => marmitaria.NomeFantasia).HasMaxLength(TamanhoMaximoNome);
        builder.Property(marmitaria => marmitaria.RazaoSocial).HasMaxLength(TamanhoMaximoRazaoSocial);
        builder.Property(marmitaria => marmitaria.Endereco).HasMaxLength(TamanhoMaximoEndereco);
        builder.Property(marmitaria => marmitaria.Localizacao)
            .HasConversion<CoordenadaConverter>().HasColumnType(TipoGeografiaPonto);
        builder.Property(marmitaria => marmitaria.TipoVenda).HasConversion<string>().HasMaxLength(TamanhoMaximoEnum);
        builder.Property(marmitaria => marmitaria.PrecoMedioMarmita)
            .HasConversion<DinheiroConverter>().HasPrecision(PrecisaoDinheiro, CasasDecimaisDinheiro);
        builder.Property(marmitaria => marmitaria.CustoEmbalagemAtual)
            .HasConversion<DinheiroConverter>().HasPrecision(PrecisaoDinheiro, CasasDecimaisDinheiro);

        ConfigurarContato(builder);
        ConfigurarJanelaRecebimento(builder);
    }

    private static void ConfigurarContato(EntityTypeBuilder<Marmitaria> builder)
    {
        builder.OwnsOne(marmitaria => marmitaria.Contato, contato =>
        {
            contato.Property(dados => dados.Nome).HasColumnName("contato_nome").HasMaxLength(TamanhoMaximoNome);
            contato.Property(dados => dados.Telefone).HasColumnName("contato_telefone").HasMaxLength(TamanhoMaximoTelefone);
            contato.Property(dados => dados.Email).HasColumnName("contato_email").HasMaxLength(TamanhoMaximoEmail);
        });
    }

    private static void ConfigurarJanelaRecebimento(EntityTypeBuilder<Marmitaria> builder)
    {
        builder.OwnsOne(marmitaria => marmitaria.JanelaRecebimento, janela =>
        {
            janela.Property(dados => dados.Inicio).HasColumnName("janela_recebimento_inicio");
            janela.Property(dados => dados.Fim).HasColumnName("janela_recebimento_fim");
        });
    }
}
