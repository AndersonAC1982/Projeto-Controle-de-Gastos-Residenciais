using FrontendAspNet.Models;
using FrontendAspNet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FrontendAspNet.Controllers;

[Route("[controller]")]
public class CategoriasController : Controller
{
    private readonly BackendApiClient _api;

    public CategoriasController(BackendApiClient api)
    {
        _api = api;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int? editId, CancellationToken cancellationToken)
    {
        var page = await BuildPageModelAsync(
            editId,
            form: null,
            errorMessage: TempData["Error"] as string,
            successMessage: TempData["Success"] as string,
            cancellationToken);

        return View(page);
    }

    [HttpPost("salvar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salvar(CategoriaFormModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var pageWithValidationError = await BuildPageModelAsync(
                editId: null,
                form,
                GetModelStateError(ModelState),
                successMessage: null,
                cancellationToken);

            return View("Index", pageWithValidationError);
        }

        try
        {
            var categoria = new CategoriaDto
            {
                Id = form.Id ?? 0,
                Nome = form.Nome.Trim(),
                Tipo = form.Tipo
            };

            if (form.Id.HasValue)
            {
                await _api.UpdateCategoriaAsync(form.Id.Value, categoria, cancellationToken);
                TempData["Success"] = "Categoria atualizada com sucesso.";
            }
            else
            {
                await _api.CreateCategoriaAsync(categoria, cancellationToken);
                TempData["Success"] = "Categoria criada com sucesso.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            var pageWithError = await BuildPageModelAsync(
                editId: null,
                form,
                ex.Message,
                successMessage: null,
                cancellationToken);

            return View("Index", pageWithError);
        }
    }

    [HttpPost("excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _api.DeleteCategoriaAsync(id, cancellationToken);
            TempData["Success"] = "Categoria excluida com sucesso.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<CategoriasPageViewModel> BuildPageModelAsync(
        int? editId,
        CategoriaFormModel? form,
        string? errorMessage,
        string? successMessage,
        CancellationToken cancellationToken)
    {
        var categorias = await _api.GetCategoriasAsync(cancellationToken);
        var resolvedForm = form ?? new CategoriaFormModel();
        var resolvedError = errorMessage;

        if (form is null && editId.HasValue)
        {
            var categoria = categorias.FirstOrDefault(c => c.Id == editId.Value);
            if (categoria is null)
            {
                resolvedError = "Categoria nao encontrada para edicao.";
            }
            else
            {
                resolvedForm = new CategoriaFormModel
                {
                    Id = categoria.Id,
                    Nome = categoria.Nome,
                    Tipo = categoria.Tipo
                };
            }
        }

        return new CategoriasPageViewModel
        {
            Categorias = categorias,
            Form = resolvedForm,
            ErrorMessage = resolvedError,
            SuccessMessage = successMessage
        };
    }

    private static string GetModelStateError(ModelStateDictionary modelState)
    {
        var errors = modelState.Values
            .SelectMany(value => value.Errors)
            .Select(error => error.ErrorMessage)
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .ToList();

        return errors.Count > 0 ? string.Join(" ", errors) : "Dados invalidos.";
    }
}
