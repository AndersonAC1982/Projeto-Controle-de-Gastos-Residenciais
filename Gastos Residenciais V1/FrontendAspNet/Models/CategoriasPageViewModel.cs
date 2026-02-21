using System.ComponentModel.DataAnnotations;

namespace FrontendAspNet.Models;

public class CategoriasPageViewModel
{
    public List<CategoriaDto> Categorias { get; set; } = [];
    public CategoriaFormModel Form { get; set; } = new();
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }
}

public class CategoriaFormModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da categoria.")]
    [StringLength(50, ErrorMessage = "O nome deve ter no maximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o tipo da categoria.")]
    public string Tipo { get; set; } = "Despesa";
}
