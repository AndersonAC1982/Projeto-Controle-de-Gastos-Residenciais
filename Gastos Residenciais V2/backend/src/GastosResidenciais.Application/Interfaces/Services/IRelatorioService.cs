using GastosResidenciais.Application.Contracts.Relatorios;

namespace GastosResidenciais.Application.Interfaces.Services;

public interface IRelatorioService
{
    Task<IReadOnlyList<RelatorioPessoaDto>> ObterTotaisPorPessoaAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RelatorioCategoriaDto>> ObterTotaisPorCategoriaAsync(CancellationToken cancellationToken = default);
}