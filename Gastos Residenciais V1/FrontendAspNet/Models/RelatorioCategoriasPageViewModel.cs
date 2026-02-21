namespace FrontendAspNet.Models;

public class RelatorioCategoriasPageViewModel
{
    public List<RelatorioCategoriaDto> Linhas { get; set; } = [];
    public string? ErrorMessage { get; set; }
}
