using Kyra.Application.Abstracoes;
using Kyra.Domain.Cadastros;
using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Commands.AtualizarMarmitaria;

/// <summary>
/// Atualiza a marmitaria, se existir.
/// </summary>
public sealed class AtualizarMarmitariaCommandHandler
    : IRequestHandler<AtualizarMarmitariaCommand, Result<AtualizarMarmitariaResponse>>
{
    private readonly IMarmitariaRepository _marmitariaRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Cria uma instância de <see cref="AtualizarMarmitariaCommandHandler"/>.
    /// </summary>
    /// <param name="marmitariaRepository">Repositório de marmitarias.</param>
    /// <param name="unitOfWork">Unidade de trabalho.</param>
    public AtualizarMarmitariaCommandHandler(IMarmitariaRepository marmitariaRepository, IUnitOfWork unitOfWork)
    {
        _marmitariaRepository = marmitariaRepository;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<AtualizarMarmitariaResponse>> Handle(
        AtualizarMarmitariaCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        Marmitaria? marmitaria = await _marmitariaRepository.ObterPorIdAsync(request.Id, cancellationToken);
        if (marmitaria is null)
        {
            return Result.Failure<AtualizarMarmitariaResponse>(ErrosDeMarmitaria.NaoEncontrada(request.Id));
        }

        marmitaria.Atualizar(MapeadorDeMarmitaria.ParaDados(request.Dados));
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return Result.Success(new AtualizarMarmitariaResponse(marmitaria.Id));
    }
}
