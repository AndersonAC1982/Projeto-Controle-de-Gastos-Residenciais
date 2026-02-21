using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Domain.Entities;
using GastosResidenciais.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Infrastructure.Repositories;

public sealed class PessoaRepository : IPessoaRepository
{
    private readonly AppDbContext _context;

    public PessoaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Pessoa>> ObterTodasAsync(CancellationToken cancellationToken = default)
        => await _context.Pessoas
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .ToListAsync(cancellationToken);

    public async Task<Pessoa?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Pessoas
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Pessoa> CriarAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
    {
        _context.Pessoas.Add(pessoa);
        await _context.SaveChangesAsync(cancellationToken);
        return pessoa;
    }

    public async Task AtualizarAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
    {
        _context.Pessoas.Update(pessoa);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExcluirAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
    {
        _context.Pessoas.Remove(pessoa);
        await _context.SaveChangesAsync(cancellationToken);
    }
}