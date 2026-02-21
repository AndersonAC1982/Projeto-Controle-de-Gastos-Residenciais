using GastosResidenciais.Application.Contracts.Categorias;

namespace GastosResidenciais.Application.Interfaces.Services;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> ObterTodasAsync(CancellationToken cancellationToken = default);
    Task<CategoriaDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CategoriaDto> CriarAsync(CategoriaUpsertDto dto, CancellationToken cancellationToken = default);
    Task AtualizarAsync(int id, CategoriaUpsertDto dto, CancellationToken cancellationToken = default);
    Task ExcluirAsync(int id, CancellationToken cancellationToken = default);
}