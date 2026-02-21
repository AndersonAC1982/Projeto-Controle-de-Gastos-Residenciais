using GastosResidenciais.Domain.Entities;

namespace GastosResidenciais.Application.Interfaces.Repositories;

public interface ICategoriaRepository
{
    Task<IReadOnlyList<Categoria>> ObterTodasAsync(CancellationToken cancellationToken = default);
    Task<Categoria?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Categoria> CriarAsync(Categoria categoria, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Categoria categoria, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Categoria categoria, CancellationToken cancellationToken = default);
    Task<bool> ExistePorNomeAsync(string nome, int? idIgnorar = null, CancellationToken cancellationToken = default);
    Task<bool> PossuiTransacoesAsync(int id, CancellationToken cancellationToken = default);
}