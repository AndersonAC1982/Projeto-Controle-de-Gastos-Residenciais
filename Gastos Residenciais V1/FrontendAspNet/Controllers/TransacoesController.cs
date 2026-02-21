using System.Globalization;
using FrontendAspNet.Models;
using FrontendAspNet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FrontendAspNet.Controllers;

[Route("[controller]")]
public class TransacoesController : Controller
{
    private static readonly CultureInfo PtBrCulture = CultureInfo.GetCultureInfo("pt-BR");
    private readonly BackendApiClient _api;

    public TransacoesController(BackendApiClient api)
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
    public async Task<IActionResult> Salvar(TransacaoFormModel form, CancellationToken cancellationToken)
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

        if (!TryParseCurrency(form.Valor, out var valor))
        {
            var pageWithInvalidValue = await BuildPageModelAsync(
                editId: null,
                form,
                "Valor invalido.",
                successMessage: null,
                cancellationToken);

            return View("Index", pageWithInvalidValue);
        }

        if (!DateTime.TryParseExact(form.Data, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            var pageWithInvalidDate = await BuildPageModelAsync(
                editId: null,
                form,
                "Data invalida. Use o formato AAAA-MM-DD.",
                successMessage: null,
                cancellationToken);

            return View("Index", pageWithInvalidDate);
        }

        try
        {
            var pessoasTask = _api.GetPessoasAsync(cancellationToken);
            var categoriasTask = _api.GetCategoriasAsync(cancellationToken);
            await Task.WhenAll(pessoasTask, categoriasTask);

            var pessoa = pessoasTask.Result.FirstOrDefault(p => p.Id == form.PessoaId);
            if (pessoa is null)
            {
                var pageWithMissingPessoa = await BuildPageModelAsync(
                    editId: null,
                    form,
                    "Pessoa nao encontrada.",
                    successMessage: null,
                    cancellationToken);

                return View("Index", pageWithMissingPessoa);
            }

            if (pessoa.Idade.HasValue && pessoa.Idade.Value < 18 && form.Tipo == "Receita")
            {
                var pageWithMinorRule = await BuildPageModelAsync(
                    editId: null,
                    form,
                    "Menores de idade so podem registrar despesas.",
                    successMessage: null,
                    cancellationToken);

                return View("Index", pageWithMinorRule);
            }

            var categoria = categoriasTask.Result.FirstOrDefault(c => c.Id == form.CategoriaId);
            if (categoria is null)
            {
                var pageWithMissingCategoria = await BuildPageModelAsync(
                    editId: null,
                    form,
                    "Categoria nao encontrada.",
                    successMessage: null,
                    cancellationToken);

                return View("Index", pageWithMissingCategoria);
            }

            if (!CategoriaCombinaComTipo(categoria, form.Tipo))
            {
                var pageWithTypeMismatch = await BuildPageModelAsync(
                    editId: null,
                    form,
                    "Categoria invalida para o tipo da transacao.",
                    successMessage: null,
                    cancellationToken);

                return View("Index", pageWithTypeMismatch);
            }

            var transacao = new TransacaoInputDto
            {
                Id = form.Id,
                Descricao = form.Descricao.Trim(),
                Valor = valor,
                Tipo = form.Tipo,
                Data = form.Data,
                PessoaId = form.PessoaId,
                CategoriaId = form.CategoriaId
            };

            if (form.Id.HasValue)
            {
                await _api.UpdateTransacaoAsync(form.Id.Value, transacao, cancellationToken);
                TempData["Success"] = "Transacao atualizada com sucesso.";
            }
            else
            {
                await _api.CreateTransacaoAsync(transacao, cancellationToken);
                TempData["Success"] = "Transacao criada com sucesso.";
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
            await _api.DeleteTransacaoAsync(id, cancellationToken);
            TempData["Success"] = "Transacao excluida com sucesso.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<TransacoesPageViewModel> BuildPageModelAsync(
        int? editId,
        TransacaoFormModel? form,
        string? errorMessage,
        string? successMessage,
        CancellationToken cancellationToken)
    {
        var transacoesTask = _api.GetTransacoesAsync(cancellationToken);
        var pessoasTask = _api.GetPessoasAsync(cancellationToken);
        var categoriasTask = _api.GetCategoriasAsync(cancellationToken);
        await Task.WhenAll(transacoesTask, pessoasTask, categoriasTask);

        var transacoes = transacoesTask.Result
            .OrderByDescending(t => t.Data)
            .ThenByDescending(t => t.Id)
            .ToList();

        var pessoas = pessoasTask.Result
            .OrderBy(p => p.Nome)
            .ToList();

        var categorias = categoriasTask.Result
            .OrderBy(c => c.Nome)
            .ToList();

        var resolvedForm = form ?? new TransacaoFormModel
        {
            Tipo = "Despesa",
            Data = DateTime.Today.ToString("yyyy-MM-dd")
        };
        var resolvedError = errorMessage;

        if (form is null && editId.HasValue)
        {
            var transacao = transacoes.FirstOrDefault(t => t.Id == editId.Value);
            if (transacao is null)
            {
                resolvedError = "Transacao nao encontrada para edicao.";
            }
            else
            {
                resolvedForm = new TransacaoFormModel
                {
                    Id = transacao.Id,
                    Descricao = transacao.Descricao,
                    Valor = FormatCurrencyInput(transacao.Valor),
                    Tipo = transacao.Tipo,
                    Data = transacao.Data.ToString("yyyy-MM-dd"),
                    PessoaId = transacao.PessoaId,
                    CategoriaId = transacao.CategoriaId
                };
            }
        }

        return new TransacoesPageViewModel
        {
            Transacoes = transacoes,
            Pessoas = pessoas,
            Categorias = categorias,
            Form = resolvedForm,
            ErrorMessage = resolvedError,
            SuccessMessage = successMessage
        };
    }

    private static bool CategoriaCombinaComTipo(CategoriaDto categoria, string tipoTransacao)
    {
        return string.Equals(categoria.Tipo, "Ambas", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(categoria.Tipo, tipoTransacao, StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryParseCurrency(string input, out decimal value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var sanitized = input.Trim()
            .Replace("R$", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace(" ", string.Empty);

        if (decimal.TryParse(sanitized, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, PtBrCulture, out value))
        {
            return true;
        }

        sanitized = sanitized.Replace(".", string.Empty).Replace(",", ".");
        return decimal.TryParse(sanitized, NumberStyles.Number | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
    }

    private static string FormatCurrencyInput(decimal value) => value.ToString("N2", PtBrCulture);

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
