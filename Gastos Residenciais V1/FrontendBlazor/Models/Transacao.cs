namespace FrontendBlazor.Models;

public class Transacao
{
    public int Id { get; set; }
    public string Descricao { get; set; } = "";
    public decimal Valor { get; set; }
    public string Tipo { get; set; } = "Despesa";
    public string Data { get; set; } = "";
    public int PessoaId { get; set; }
    public string? PessoaNome { get; set; }
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
    public string DataCriacao { get; set; } = "";
}
