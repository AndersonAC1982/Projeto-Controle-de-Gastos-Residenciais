using FrontendAspNet.Models;
using FrontendAspNet.Services;
using Microsoft.AspNetCore.Mvc;

namespace FrontendAspNet.Controllers;

[Route("[controller]")]
public class RelatoriosController : Controller
{
    private readonly BackendApiClient _api;

    public RelatoriosController(BackendApiClient api)
    {
        _api = api;
    }

    [HttpGet("pessoas")]
    public async Task<IActionResult> Pessoas(CancellationToken cancellationToken)
    {
        try
        {
            var linhas = await _api.GetRelatorioPessoasAsync(cancellationToken);
            return View(new RelatorioPessoasPageViewModel { Linhas = linhas });
        }
        catch (Exception ex)
        {
            return View(new RelatorioPessoasPageViewModel { ErrorMessage = ex.Message });
        }
    }

    [HttpGet("categorias")]
    public async Task<IActionResult> Categorias(CancellationToken cancellationToken)
    {
        try
        {
            var linhas = await _api.GetRelatorioCategoriasAsync(cancellationToken);
            return View(new RelatorioCategoriasPageViewModel { Linhas = linhas });
        }
        catch (Exception ex)
        {
            return View(new RelatorioCategoriasPageViewModel { ErrorMessage = ex.Message });
        }
    }
}
