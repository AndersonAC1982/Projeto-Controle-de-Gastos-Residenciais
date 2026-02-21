using GastosResidenciais.Application.Contracts.Categorias;
using GastosResidenciais.Application.Exceptions;
using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Application.Services;
using GastosResidenciais.Domain.Entities;
using GastosResidenciais.Domain.Enums;

namespace GastosResidenciais.Application.Tests;

public class CategoriaServiceTests
{
    [Fact]
    public async Task CriarAsync_DeveLancarQuandoNomeDuplicado()
    {
        var repository = new FakeCategoriaRepository();
        repository.Itens.Add(new Categoria { Id = 1, Nome = "Mercado", Tipo = TipoTransacao.Despesa });
        var service = new CategoriaService(repository);

        var exception = await Assert.ThrowsAsync<AppException>(() =>
            service.CriarAsync(new CategoriaUpsertDto("Mercado", "Despesa")));

        Assert.Equal("Ja existe uma categoria com esse nome.", exception.Message);
    }

    [Fact]
    public async Task ExcluirAsync_DeveLancarQuandoCategoriaTemTransacoes()
    {
        var repository = new FakeCategoriaRepository();
        repository.Itens.Add(new Categoria { Id = 1, Nome = "Mercado", Tipo = TipoTransacao.Despesa });
        repository.CategoriasComTransacoes.Add(1);
        var service = new CategoriaService(repository);

        var exception = await Assert.ThrowsAsync<AppException>(() => service.ExcluirAsync(1));

        Assert.Equal("Categoria possui transacoes vinculadas e nao pode ser removida.", exception.Message);
    }

    [Fact]
    public async Task CriarAsync_DeveCriarCategoriaValida()
    {
        var repository = new FakeCategoriaRepository();
        var service = new CategoriaService(repository);

        var result = await service.CriarAsync(new CategoriaUpsertDto("Salario", "Receita"));

        Assert.Equal("Salario", result.Nome);
        Assert.Equal("Receita", result.Tipo);
        Assert.Single(repository.Itens);
    }
}

internal sealed class FakeCategoriaRepository : ICategoriaRepository
{
    private int _nextId = 1;
    public List<Categoria> Itens { get; } = [];
    public HashSet<int> CategoriasComTransacoes { get; } = [];

    public Task<IReadOnlyList<Categoria>> ObterTodasAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Categoria>>(Itens);

    public Task<Categoria?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Itens.FirstOrDefault(x => x.Id == id));

    public Task<Categoria> CriarAsync(Categoria categoria, CancellationToken cancellationToken = default)
    {
        if (categoria.Id == 0)
        {
            categoria.Id = _nextId++;
        }

        Itens.Add(categoria);
        return Task.FromResult(categoria);
    }

    public Task AtualizarAsync(Categoria categoria, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task ExcluirAsync(Categoria categoria, CancellationToken cancellationToken = default)
    {
        Itens.Remove(categoria);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorNomeAsync(string nome, int? idIgnorar = null, CancellationToken cancellationToken = default)
    {
        var exists = Itens.Any(x =>
            x.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase) &&
            (!idIgnorar.HasValue || x.Id != idIgnorar.Value));

        return Task.FromResult(exists);
    }

    public Task<bool> PossuiTransacoesAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(CategoriasComTransacoes.Contains(id));
}
