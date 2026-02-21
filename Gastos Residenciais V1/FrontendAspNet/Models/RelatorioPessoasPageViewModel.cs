namespace FrontendAspNet.Models;

public class RelatorioPessoasPageViewModel
{
    public List<RelatorioPessoaDto> Linhas { get; set; } = [];
    public string? ErrorMessage { get; set; }
}
