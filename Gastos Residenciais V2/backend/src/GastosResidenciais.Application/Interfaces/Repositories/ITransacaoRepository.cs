using GastosResidenciais.Domain.Entities;

namespace GastosResidenciais.Application.Interfaces.Repositories;

public interface ITransacaoRepository
{
    Task<IReadOnlyList<Transacao>> ObterTodasComRelacionamentosAsync(CancellationToken cancellationToken = default);
    Task<Transacao?> ObterPorIdComRelacionamentosAsync(int id, CancellationToken cancellationToken = default);
    Task<Transacao?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Transacao> CriarAsync(Transacao transacao, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Transacao transacao, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Transacao transacao, CancellationToken cancellationToken = default);
}