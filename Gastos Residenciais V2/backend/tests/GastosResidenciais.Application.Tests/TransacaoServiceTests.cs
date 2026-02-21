using GastosResidenciais.Application.Contracts.Transacoes;
using GastosResidenciais.Application.Exceptions;
using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Application.Services;
using GastosResidenciais.Domain.Entities;
using GastosResidenciais.Domain.Enums;

namespace GastosResidenciais.Application.Tests;

public class TransacaoServiceTests
{
    [Fact]
    public async Task CriarAsync_DeveLancarQuandoMenorTentaReceita()
    {
        var pessoas = new FakePessoaRepository();
        var categorias = new FakeCategoriaRepository();
        var transacoes = new FakeTransacaoRepository(pessoas.Itens, categorias.Itens);

        await pessoas.CriarAsync(new Pessoa { Nome = "Ana", Idade = 16 });
        await categorias.CriarAsync(new Categoria { Nome = "Salario", Tipo = TipoTransacao.Receita });

        var service = new TransacaoService(transacoes, pessoas, categorias);

        var exception = await Assert.ThrowsAsync<AppException>(() =>
            service.CriarAsync(new TransacaoUpsertDto(
                "Mesada",
                100,
                "Receita",
                DateOnly.FromDateTime(DateTime.Today),
                1,
                1)));

        Assert.Equal("Menores de 18 anos nao podem registrar receita.", exception.Message);
    }

    [Fact]
    public async Task CriarAsync_DeveLancarQuandoCategoriaNaoCombinaComTipo()
    {
        var pessoas = new FakePessoaRepository();
        var categorias = new FakeCategoriaRepository();
        var transacoes = new FakeTransacaoRepository(pessoas.Itens, categorias.Itens);

        await pessoas.CriarAsync(new Pessoa { Nome = "Carlos", Idade = 35 });
        await categorias.CriarAsync(new Categoria { Nome = "Mercado", Tipo = TipoTransacao.Despesa });

        var service = new TransacaoService(transacoes, pessoas, categorias);

        var exception = await Assert.ThrowsAsync<AppException>(() =>
            service.CriarAsync(new TransacaoUpsertDto(
                "Compra",
                200,
                "Receita",
                DateOnly.FromDateTime(DateTime.Today),
                1,
                1)));

        Assert.Equal("Categoria deve ter o mesmo tipo da transacao.", exception.Message);
    }

    [Fact]
    public async Task CriarAsync_DeveCriarTransacaoValida()
    {
        var pessoas = new FakePessoaRepository();
        var categorias = new FakeCategoriaRepository();
        var transacoes = new FakeTransacaoRepository(pessoas.Itens, categorias.Itens);

        await pessoas.CriarAsync(new Pessoa { Nome = "Marcos", Idade = 40 });
        await categorias.CriarAsync(new Categoria { Nome = "Salario", Tipo = TipoTransacao.Receita });

        var service = new TransacaoService(transacoes, pessoas, categorias);

        var result = await service.CriarAsync(new TransacaoUpsertDto(
            "Pagamento",
            5000,
            "Receita",
            DateOnly.FromDateTime(DateTime.Today),
            1,
            1));

        Assert.Equal("Pagamento", result.Descricao);
        Assert.Equal(5000, result.Valor);
        Assert.Equal("Receita", result.Tipo);
        Assert.Single(transacoes.Itens);
    }
}

internal sealed class FakeTransacaoRepository : ITransacaoRepository
{
    private readonly List<Pessoa> _pessoas;
    private readonly List<Categoria> _categorias;
    private int _nextId = 1;

    public FakeTransacaoRepository(List<Pessoa> pessoas, List<Categoria> categorias)
    {
        _pessoas = pessoas;
        _categorias = categorias;
    }

    public List<Transacao> Itens { get; } = [];

    public Task<IReadOnlyList<Transacao>> ObterTodasComRelacionamentosAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Transacao>>(Itens);

    public Task<Transacao?> ObterPorIdComRelacionamentosAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = Itens.FirstOrDefault(x => x.Id == id);
        if (item is not null)
        {
            item.Pessoa = _pessoas.FirstOrDefault(x => x.Id == item.PessoaId) ?? new Pessoa();
            item.Categoria = _categorias.FirstOrDefault(x => x.Id == item.CategoriaId) ?? new Categoria();
        }

        return Task.FromResult(item);
    }

    public Task<Transacao?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Itens.FirstOrDefault(x => x.Id == id));

    public Task<Transacao> CriarAsync(Transacao transacao, CancellationToken cancellationToken = default)
    {
        if (transacao.Id == 0)
        {
            transacao.Id = _nextId++;
        }

        Itens.Add(transacao);
        return Task.FromResult(transacao);
    }

    public Task AtualizarAsync(Transacao transacao, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task ExcluirAsync(Transacao transacao, CancellationToken cancellationToken = default)
    {
        Itens.Remove(transacao);
        return Task.CompletedTask;
    }
}
