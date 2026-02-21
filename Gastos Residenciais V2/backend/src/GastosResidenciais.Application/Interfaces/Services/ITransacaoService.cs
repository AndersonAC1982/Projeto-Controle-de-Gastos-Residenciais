using GastosResidenciais.Application.Contracts.Transacoes;

namespace GastosResidenciais.Application.Interfaces.Services;

public interface ITransacaoService
{
    Task<IReadOnlyList<TransacaoDto>> ObterTodasAsync(CancellationToken cancellationToken = default);
    Task<TransacaoDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TransacaoDto> CriarAsync(TransacaoUpsertDto dto, CancellationToken cancellationToken = default);
    Task AtualizarAsync(int id, TransacaoUpsertDto dto, CancellationToken cancellationToken = default);
    Task ExcluirAsync(int id, CancellationToken cancellationToken = default);
}