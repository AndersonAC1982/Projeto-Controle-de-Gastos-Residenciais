using GastosResidenciais.Application.Contracts.Relatorios;
using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Application.Interfaces.Services;
using GastosResidenciais.Domain.Enums;

namespace GastosResidenciais.Application.Services;

public sealed class RelatorioService : IRelatorioService
{
    private readonly ITransacaoRepository _transacaoRepository;

    public RelatorioService(ITransacaoRepository transacaoRepository)
    {
        _transacaoRepository = transacaoRepository;
    }

    public async Task<IReadOnlyList<RelatorioPessoaDto>> ObterTotaisPorPessoaAsync(CancellationToken cancellationToken = default)
    {
        var transacoes = await _transacaoRepository.ObterTodasComRelacionamentosAsync(cancellationToken);

        return transacoes
            .GroupBy(t => new { t.PessoaId, PessoaNome = t.Pessoa.Nome })
            .Select(g =>
            {
                var receitas = g.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor);
                var despesas = g.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor);

                return new RelatorioPessoaDto(
                    g.Key.PessoaId,
                    g.Key.PessoaNome,
                    receitas,
                    despesas,
                    receitas - despesas
                );
            })
            .OrderByDescending(x => x.Saldo)
            .ToList();
    }

    public async Task<IReadOnlyList<RelatorioCategoriaDto>> ObterTotaisPorCategoriaAsync(CancellationToken cancellationToken = default)
    {
        var transacoes = await _transacaoRepository.ObterTodasComRelacionamentosAsync(cancellationToken);

        return transacoes
            .GroupBy(t => new { t.CategoriaId, CategoriaNome = t.Categoria.Nome, t.Categoria.Tipo })
            .Select(g =>
            {
                var totalBruto = g.Sum(t => t.Valor);
                var total = g.Key.Tipo == TipoTransacao.Receita ? totalBruto : -totalBruto;

                return new RelatorioCategoriaDto(
                    g.Key.CategoriaId,
                    g.Key.CategoriaNome,
                    TipoTransacaoParser.ToApiString(g.Key.Tipo),
                    total
                );
            })
            .Where(x => x.Total != 0)
            .OrderByDescending(x => x.Total)
            .ToList();
    }
}