using FluentValidation.Results;
using Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;

namespace Kyra.Application.Tests.Features.Marmitarias;

public class CriarMarmitariaCommandValidatorTests
{
    private readonly CriarMarmitariaCommandValidator _validador = new();

    [Fact]
    public void Validate_EntradaValida_NaoTemErros()
    {
        ValidationResult resultado = _validador.Validate(new CriarMarmitariaCommand(MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Entrada()));

        resultado.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_CnpjInvalido_ApontaCnpj()
    {
        ValidationResult resultado = _validador.Validate(new CriarMarmitariaCommand("11.222.333/0001-82", MarmitariaDeTeste.Entrada()));

        resultado.Errors.Should().ContainSingle(erro => erro.PropertyName == "Cnpj");
    }

    [Fact]
    public void Validate_LatitudeSemLongitude_ApontaLongitude()
    {
        CriarMarmitariaCommand command = new(MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Entrada() with { Latitude = -30.03 });

        ValidationResult resultado = _validador.Validate(command);

        resultado.Errors.Should().ContainSingle(erro => erro.PropertyName == "Dados.Longitude");
    }

    [Fact]
    public void Validate_JanelaComFimAntesDoInicio_ApontaFimDaJanela()
    {
        CriarMarmitariaCommand command = new(
            MarmitariaDeTeste.CnpjValido,
            MarmitariaDeTeste.Entrada() with { JanelaRecebimentoInicio = new TimeOnly(11, 0), JanelaRecebimentoFim = new TimeOnly(8, 0) });

        ValidationResult resultado = _validador.Validate(command);

        resultado.Errors.Should().ContainSingle(erro => erro.PropertyName == "Dados.JanelaRecebimentoFim");
    }

    [Fact]
    public void Validate_DiasDeEntregaRepetidos_ApontaDiasDeEntrega()
    {
        CriarMarmitariaCommand command = new(
            MarmitariaDeTeste.CnpjValido,
            MarmitariaDeTeste.Entrada() with { DiasEntregaPotes = [DayOfWeek.Monday, DayOfWeek.Monday] });

        ValidationResult resultado = _validador.Validate(command);

        resultado.Errors.Should().ContainSingle(erro => erro.PropertyName == "Dados.DiasEntregaPotes");
    }

    [Fact]
    public void Validate_TelefoneSemNomeDoContato_ApontaNomeDoContato()
    {
        CriarMarmitariaCommand command = new(MarmitariaDeTeste.CnpjValido, MarmitariaDeTeste.Entrada() with { ContatoTelefone = "51 99999-0000" });

        ValidationResult resultado = _validador.Validate(command);

        resultado.Errors.Should().ContainSingle(erro => erro.PropertyName == "Dados.ContatoNome");
    }
}
