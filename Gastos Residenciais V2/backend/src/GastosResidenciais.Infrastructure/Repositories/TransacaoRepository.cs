using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Domain.Entities;
using GastosResidenciais.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Infrastructure.Repositories;

public sealed class TransacaoRepository : ITransacaoRepository
{
    private readonly AppDbContext _context;

    public TransacaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Transacao>> ObterTodasComRelacionamentosAsync(CancellationToken cancellationToken = default)
        => await _context.Transacoes
            .AsNoTracking()
            .Include(t => t.Pessoa)
            .Include(t => t.Categoria)
            .OrderByDescending(t => t.Data)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);

    public async Task<Transacao?> ObterPorIdComRelacionamentosAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Transacoes
            .AsNoTracking()
            .Include(t => t.Pessoa)
            .Include(t => t.Categoria)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<Transacao?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Transacoes.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<Transacao> CriarAsync(Transacao transacao, CancellationToken cancellationToken = default)
    {
        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync(cancellationToken);
        return transacao;
    }

    public async Task AtualizarAsync(Transacao transacao, CancellationToken cancellationToken = default)
    {
        _context.Transacoes.Update(transacao);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExcluirAsync(Transacao transacao, CancellationToken cancellationToken = default)
    {
        _context.Transacoes.Remove(transacao);
        await _context.SaveChangesAsync(cancellationToken);
    }
}