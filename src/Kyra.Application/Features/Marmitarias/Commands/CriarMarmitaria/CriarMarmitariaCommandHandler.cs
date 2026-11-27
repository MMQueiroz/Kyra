using Kyra.Application.Abstracoes;
using Kyra.Domain.Cadastros;
using Kyra.Domain.ObjetosDeValor;
using Kyra.Domain.Resultados;
using MediatR;

namespace Kyra.Application.Features.Marmitarias.Commands.CriarMarmitaria;

/// <summary>
/// Cadastra a marmitaria se o CNPJ ainda não existir.
/// </summary>
public sealed class CriarMarmitariaCommandHandler : IRequestHandler<CriarMarmitariaCommand, Result<CriarMarmitariaResponse>>
{
    private readonly IMarmitariaRepository _marmitariaRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Cria uma instância de <see cref="CriarMarmitariaCommandHandler"/>.
    /// </summary>
    /// <param name="marmitariaRepository">Repositório de marmitarias.</param>
    /// <param name="unitOfWork">Unidade de trabalho.</param>
    public CriarMarmitariaCommandHandler(IMarmitariaRepository marmitariaRepository, IUnitOfWork unitOfWork)
    {
        _marmitariaRepository = marmitariaRepository;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<CriarMarmitariaResponse>> Handle(
        CriarMarmitariaCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var cnpj = Cnpj.Criar(request.Cnpj);
        if (await _marmitariaRepository.ExisteComCnpjAsync(cnpj, cancellationToken))
        {
            return Result.Failure<CriarMarmitariaResponse>(ErrosDeMarmitaria.CnpjJaCadastrado(cnpj));
        }

        Marmitaria marmitaria = new(Guid.NewGuid(), cnpj, MapeadorDeMarmitaria.ParaDados(request.Dados));
        await _marmitariaRepository.AdicionarAsync(marmitaria, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return Result.Success(new CriarMarmitariaResponse(marmitaria.Id));
    }
}
