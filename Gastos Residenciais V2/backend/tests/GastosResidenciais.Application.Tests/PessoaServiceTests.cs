using GastosResidenciais.Application.Contracts.Pessoas;
using GastosResidenciais.Application.Exceptions;
using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Application.Services;
using GastosResidenciais.Domain.Entities;

namespace GastosResidenciais.Application.Tests;

public class PessoaServiceTests
{
    [Fact]
    public async Task CriarAsync_DeveLancarQuandoIdadeInvalida()
    {
        var repository = new FakePessoaRepository();
        var service = new PessoaService(repository);

        var exception = await Assert.ThrowsAsync<AppException>(() =>
            service.CriarAsync(new PessoaUpsertDto("Maria", 200)));

        Assert.Equal("A idade deve estar entre 0 e 150.", exception.Message);
    }

    [Fact]
    public async Task CriarAsync_DevePersistirComNomeTratado()
    {
        var repository = new FakePessoaRepository();
        var service = new PessoaService(repository);

        var result = await service.CriarAsync(new PessoaUpsertDto("  Joao  ", 25));

        Assert.Equal("Joao", result.Nome);
        Assert.Equal(25, result.Idade);
        Assert.Single(repository.Itens);
    }
}

internal sealed class FakePessoaRepository : IPessoaRepository
{
    private int _nextId = 1;
    public List<Pessoa> Itens { get; } = [];

    public Task<IReadOnlyList<Pessoa>> ObterTodasAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Pessoa>>(Itens);

    public Task<Pessoa?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Itens.FirstOrDefault(x => x.Id == id));

    public Task<Pessoa> CriarAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
    {
        if (pessoa.Id == 0)
        {
            pessoa.Id = _nextId++;
        }

        Itens.Add(pessoa);
        return Task.FromResult(pessoa);
    }

    public Task AtualizarAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task ExcluirAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
    {
        Itens.Remove(pessoa);
        return Task.CompletedTask;
    }
}
