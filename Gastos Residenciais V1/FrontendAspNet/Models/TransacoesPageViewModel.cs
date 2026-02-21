using System.ComponentModel.DataAnnotations;

namespace FrontendAspNet.Models;

public class TransacoesPageViewModel
{
    public List<TransacaoDto> Transacoes { get; set; } = [];
    public List<PessoaDto> Pessoas { get; set; } = [];
    public List<CategoriaDto> Categorias { get; set; } = [];
    public TransacaoFormModel Form { get; set; } = new();
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }
}

public class TransacaoFormModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Informe a descricao.")]
    [StringLength(200, ErrorMessage = "A descricao deve ter no maximo 200 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o valor.")]
    public string Valor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o tipo.")]
    public string Tipo { get; set; } = "Despesa";

    [Required(ErrorMessage = "Informe a data.")]
    public string Data { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma pessoa.")]
    public int PessoaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
    public int CategoriaId { get; set; }
}
