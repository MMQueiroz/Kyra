using FluentValidation;
using Kyra.Domain.ObjetosDeValor;

namespace Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;

/// <summary>
/// Regras de entrada do cadastro de marmitaria.
/// </summary>
public sealed class CriarMarmitariaCommandValidator : AbstractValidator<CriarMarmitariaCommand>
{
    /// <summary>
    /// Cria uma instância de <see cref="CriarMarmitariaCommandValidator"/>.
    /// </summary>
    public CriarMarmitariaCommandValidator()
    {
        RuleFor(command => command.Cnpj).Must(Cnpj.EhValido).WithMessage("CNPJ inválido.");
        RuleFor(command => command.Dados).NotNull().SetValidator(new DadosMarmitariaInputValidator());
    }
}
