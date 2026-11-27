using Kyra.Api.Http;
using Kyra.Application.Features.Marmitarias;
using Kyra.Application.Features.Marmitarias.Commands.AtualizarMarmitaria;
using Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;
using Kyra.Application.Features.Marmitarias.Queries.ListarMarmitarias;
using Kyra.Application.Features.Marmitarias.Queries.ObterMarmitariaPorId;
using Kyra.Domain.Resultados;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kyra.Api.Controllers;

/// <summary>
/// Cadastro de marmitarias.
/// </summary>
[ApiController]
[Route("api/marmitarias")]
public sealed class MarmitariasController : ControllerBase
{
    private readonly ISender _mediator;

    /// <summary>
    /// Cria uma instância de <see cref="MarmitariasController"/>.
    /// </summary>
    /// <param name="mediator">Mediador dos casos de uso.</param>
    public MarmitariasController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Lista as marmitarias.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>As marmitarias, ordenadas pelo nome fantasia.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MarmitariaResumoDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<MarmitariaResumoDto>> resultado = await _mediator.Send(new ListarMarmitariasQuery(), cancellationToken);

        return this.ParaResposta(resultado, Ok);
    }

    /// <summary>
    /// Obtém o detalhe de uma marmitaria.
    /// </summary>
    /// <param name="id">Identificador.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>A marmitaria.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<MarmitariaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        Result<MarmitariaDto> resultado = await _mediator.Send(new ObterMarmitariaPorIdQuery(id), cancellationToken);

        return this.ParaResposta(resultado, Ok);
    }

    /// <summary>
    /// Cadastra uma marmitaria.
    /// </summary>
    /// <param name="command">CNPJ e dados.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>O identificador criado.</returns>
    [HttpPost]
    [ProducesResponseType<CriarMarmitariaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(CriarMarmitariaCommand command, CancellationToken cancellationToken)
    {
        Result<CriarMarmitariaResponse> resultado = await _mediator.Send(command, cancellationToken);

        return this.ParaResposta(resultado, criada => CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada));
    }

    /// <summary>
    /// Atualiza os dados de uma marmitaria. O CNPJ não muda.
    /// </summary>
    /// <param name="id">Identificador.</param>
    /// <param name="dados">Novos dados.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>O identificador atualizado.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<AtualizarMarmitariaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, DadosMarmitariaInput dados, CancellationToken cancellationToken)
    {
        Result<AtualizarMarmitariaResponse> resultado = await _mediator.Send(new AtualizarMarmitariaCommand(id, dados), cancellationToken);

        return this.ParaResposta(resultado, Ok);
    }
}
