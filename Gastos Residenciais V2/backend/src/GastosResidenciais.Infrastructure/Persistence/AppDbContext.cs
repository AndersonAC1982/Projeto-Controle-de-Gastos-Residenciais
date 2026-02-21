using GastosResidenciais.Domain.Entities;
using GastosResidenciais.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pessoa>(entity =>
        {
            entity.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Idade).IsRequired();
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.Property(x => x.Nome).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Tipo).HasConversion<string>().HasMaxLength(10).IsRequired();
            entity.HasIndex(x => x.Nome).IsUnique();
        });

        modelBuilder.Entity<Transacao>(entity =>
        {
            entity.Property(x => x.Descricao).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Valor).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(x => x.Tipo).HasConversion<string>().HasMaxLength(10).IsRequired();

            entity.HasOne(x => x.Pessoa)
                .WithMany(x => x.Transacoes)
                .HasForeignKey(x => x.PessoaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Categoria)
                .WithMany(x => x.Transacoes)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nome = "Salario", Tipo = TipoTransacao.Receita },
            new Categoria { Id = 2, Nome = "Alimentacao", Tipo = TipoTransacao.Despesa }
        );
    }
}