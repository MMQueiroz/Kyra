using FluentValidation;

namespace Kyra.Application.Features.Marmitarias;

/// <summary>
/// Regras de entrada dos dados editáveis de uma marmitaria.
/// </summary>
public sealed class DadosMarmitariaInputValidator : AbstractValidator<DadosMarmitariaInput>
{
    private const int TamanhoMaximoNome = 150;
    private const int TamanhoMaximoRazaoSocial = 200;
    private const int TamanhoMaximoEndereco = 300;
    private const int TamanhoMaximoTelefone = 30;
    private const int TamanhoMaximoEmail = 200;
    private const double LatitudeMaxima = 90;
    private const double LongitudeMaxima = 180;

    /// <summary>
    /// Cria uma instância de <see cref="DadosMarmitariaInputValidator"/>.
    /// </summary>
    public DadosMarmitariaInputValidator()
    {
        RuleFor(dados => dados.NomeFantasia).NotEmpty().WithName("Nome fantasia").MaximumLength(TamanhoMaximoNome);
        RuleFor(dados => dados.RazaoSocial).MaximumLength(TamanhoMaximoRazaoSocial).WithName("Razão social");
        RuleFor(dados => dados.Endereco).NotEmpty().WithName("Endereço").MaximumLength(TamanhoMaximoEndereco);
        RuleFor(dados => dados.TipoVenda).IsInEnum();
        RuleFor(dados => dados.PrecoMedioMarmitaReais).GreaterThanOrEqualTo(0).WithName("Preço médio da marmita");
        RuleFor(dados => dados.CustoEmbalagemAtualReais).GreaterThanOrEqualTo(0).WithName("Custo da embalagem atual");
        RuleFor(dados => dados.DiasEntregaPotes)
            .NotEmpty().WithMessage("Informe ao menos um dia de entrega de potes.")
            .Must(dias => dias.Distinct().Count() == dias.Count).WithMessage("Os dias de entrega não podem se repetir.");
        RuleForEach(dados => dados.DiasEntregaPotes).IsInEnum();
        RegrasDeLocalizacao();
        RegrasDeJanela();
        RegrasDeContato();
    }

    private void RegrasDeContato()
    {
        RuleFor(dados => dados.ContatoNome).MaximumLength(TamanhoMaximoNome);
        RuleFor(dados => dados.ContatoNome)
            .NotEmpty().When(dados => !string.IsNullOrWhiteSpace(dados.ContatoTelefone) || !string.IsNullOrWhiteSpace(dados.ContatoEmail))
            .WithMessage("Informe o nome do contato junto com o telefone ou o e-mail.");
        RuleFor(dados => dados.ContatoTelefone).MaximumLength(TamanhoMaximoTelefone);
        RuleFor(dados => dados.ContatoEmail).EmailAddress().MaximumLength(TamanhoMaximoEmail)
            .When(dados => !string.IsNullOrWhiteSpace(dados.ContatoEmail));
    }

    private void RegrasDeLocalizacao()
    {
        RuleFor(dados => dados.Latitude)
            .NotNull().When(dados => dados.Longitude.HasValue).WithMessage("Informe a latitude junto com a longitude.")
            .InclusiveBetween(-LatitudeMaxima, LatitudeMaxima);
        RuleFor(dados => dados.Longitude)
            .NotNull().When(dados => dados.Latitude.HasValue).WithMessage("Informe a longitude junto com a latitude.")
            .InclusiveBetween(-LongitudeMaxima, LongitudeMaxima);
    }

    private void RegrasDeJanela()
    {
        RuleFor(dados => dados.JanelaRecebimentoInicio)
            .NotNull().When(dados => dados.JanelaRecebimentoFim.HasValue).WithMessage("Informe o início junto com o fim da janela.");
        RuleFor(dados => dados.JanelaRecebimentoFim)
            .NotNull().When(dados => dados.JanelaRecebimentoInicio.HasValue).WithMessage("Informe o fim junto com o início da janela.")
            .GreaterThan(dados => dados.JanelaRecebimentoInicio)
            .When(dados => dados.JanelaRecebimentoInicio.HasValue && dados.JanelaRecebimentoFim.HasValue)
            .WithMessage("O fim da janela deve ser posterior ao início.");
    }
}
