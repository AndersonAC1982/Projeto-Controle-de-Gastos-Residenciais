using GastosResidenciais.Application.Contracts.Pessoas;

namespace GastosResidenciais.Application.Interfaces.Services;

public interface IPessoaService
{
    Task<IReadOnlyList<PessoaDto>> ObterTodasAsync(CancellationToken cancellationToken = default);
    Task<PessoaDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PessoaDto> CriarAsync(PessoaUpsertDto dto, CancellationToken cancellationToken = default);
    Task AtualizarAsync(int id, PessoaUpsertDto dto, CancellationToken cancellationToken = default);
    Task ExcluirAsync(int id, CancellationToken cancellationToken = default);
}