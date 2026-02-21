using GastosResidenciais.Domain.Enums;

namespace GastosResidenciais.Domain.Entities;

public class Pessoa
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();

    public bool EhMenorDeIdade => Idade < 18;
}