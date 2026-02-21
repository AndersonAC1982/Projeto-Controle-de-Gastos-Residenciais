using System.ComponentModel.DataAnnotations;

namespace FrontendAspNet.Models;

public class PessoasPageViewModel
{
    public List<PessoaDto> Pessoas { get; set; } = [];
    public PessoaFormModel Form { get; set; } = new();
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }
}

public class PessoaFormModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(200, ErrorMessage = "O nome deve ter no maximo 200 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a idade.")]
    [Range(0, 150, ErrorMessage = "A idade deve estar entre 0 e 150 anos.")]
    public int? Idade { get; set; }
}
