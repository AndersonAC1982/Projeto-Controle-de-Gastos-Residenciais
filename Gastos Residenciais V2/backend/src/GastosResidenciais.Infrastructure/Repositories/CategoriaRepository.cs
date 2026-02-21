using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Domain.Entities;
using GastosResidenciais.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Infrastructure.Repositories;

public sealed class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Categoria>> ObterTodasAsync(CancellationToken cancellationToken = default)
        => await _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync(cancellationToken);

    public async Task<Categoria?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Categorias
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<Categoria> CriarAsync(Categoria categoria, CancellationToken cancellationToken = default)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync(cancellationToken);
        return categoria;
    }

    public async Task AtualizarAsync(Categoria categoria, CancellationToken cancellationToken = default)
    {
        _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExcluirAsync(Categoria categoria, CancellationToken cancellationToken = default)
    {
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistePorNomeAsync(string nome, int? idIgnorar = null, CancellationToken cancellationToken = default)
    {
        var nomeNormalizado = nome.Trim().ToLower();

        return await _context.Categorias.AnyAsync(
            c => c.Nome.ToLower() == nomeNormalizado && (!idIgnorar.HasValue || c.Id != idIgnorar.Value),
            cancellationToken
        );
    }

    public async Task<bool> PossuiTransacoesAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Transacoes.AnyAsync(t => t.CategoriaId == id, cancellationToken);
}