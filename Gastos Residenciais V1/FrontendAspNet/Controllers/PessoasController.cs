using FrontendAspNet.Models;
using FrontendAspNet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FrontendAspNet.Controllers;

[Route("[controller]")]
public class PessoasController : Controller
{
    private readonly BackendApiClient _api;

    public PessoasController(BackendApiClient api)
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
    public async Task<IActionResult> Salvar(PessoaFormModel form, CancellationToken cancellationToken)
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
            var pessoa = new PessoaDto
            {
                Id = form.Id ?? 0,
                Nome = form.Nome.Trim(),
                Idade = form.Idade
            };

            if (form.Id.HasValue)
            {
                await _api.UpdatePessoaAsync(form.Id.Value, pessoa, cancellationToken);
                TempData["Success"] = "Pessoa atualizada com sucesso.";
            }
            else
            {
                await _api.CreatePessoaAsync(pessoa, cancellationToken);
                TempData["Success"] = "Pessoa criada com sucesso.";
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
            await _api.DeletePessoaAsync(id, cancellationToken);
            TempData["Success"] = "Pessoa excluida com sucesso.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<PessoasPageViewModel> BuildPageModelAsync(
        int? editId,
        PessoaFormModel? form,
        string? errorMessage,
        string? successMessage,
        CancellationToken cancellationToken)
    {
        var pessoas = await _api.GetPessoasAsync(cancellationToken);
        var resolvedForm = form ?? new PessoaFormModel();
        var resolvedError = errorMessage;

        if (form is null && editId.HasValue)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.Id == editId.Value);
            if (pessoa is null)
            {
                resolvedError = "Pessoa nao encontrada para edicao.";
            }
            else
            {
                resolvedForm = new PessoaFormModel
                {
                    Id = pessoa.Id,
                    Nome = pessoa.Nome,
                    Idade = pessoa.Idade
                };
            }
        }

        return new PessoasPageViewModel
        {
            Pessoas = pessoas,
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
