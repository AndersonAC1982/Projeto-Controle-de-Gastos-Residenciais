using System.ComponentModel.DataAnnotations;

namespace FrontendAspNet.Models;

public class CategoriaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da categoria.")]
    [StringLength(50, ErrorMessage = "O nome deve ter no maximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o tipo.")]
    public string Tipo { get; set; } = "Despesa";
}
