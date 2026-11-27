using FluentValidation;

namespace Kyra.Application.Features.Marmitarias.Commands.AtualizarMarmitaria;

/// <summary>
/// Regras de entrada da atualização de marmitaria.
/// </summary>
public sealed class AtualizarMarmitariaCommandValidator : AbstractValidator<AtualizarMarmitariaCommand>
{
    /// <summary>
    /// Cria uma instância de <see cref="AtualizarMarmitariaCommandValidator"/>.
    /// </summary>
    public AtualizarMarmitariaCommandValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.Dados).NotNull().SetValidator(new DadosMarmitariaInputValidator());
    }
}
