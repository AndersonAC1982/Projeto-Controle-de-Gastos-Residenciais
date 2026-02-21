using GastosResidenciais.Domain.Entities;

namespace GastosResidenciais.Application.Interfaces.Repositories;

public interface IPessoaRepository
{
    Task<IReadOnlyList<Pessoa>> ObterTodasAsync(CancellationToken cancellationToken = default);
    Task<Pessoa?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Pessoa> CriarAsync(Pessoa pessoa, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Pessoa pessoa, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Pessoa pessoa, CancellationToken cancellationToken = default);
}