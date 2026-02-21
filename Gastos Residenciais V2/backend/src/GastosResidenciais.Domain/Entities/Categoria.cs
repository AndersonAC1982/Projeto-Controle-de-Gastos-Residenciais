using GastosResidenciais.Domain.Enums;

namespace GastosResidenciais.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public TipoTransacao Tipo { get; set; } = TipoTransacao.Despesa;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}