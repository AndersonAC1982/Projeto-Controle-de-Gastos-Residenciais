using System.ComponentModel.DataAnnotations;
using FrontendAspNet.Models;

namespace FrontendAspNet.Tests;

public class FormValidationTests
{
    [Fact]
    public void PessoaFormModel_ShouldFail_WhenNomeIsEmpty()
    {
        var model = new PessoaFormModel { Nome = "", Idade = 25 };

        var results = Validate(model);

        Assert.Contains(results, r => r.ErrorMessage == "Informe o nome.");
    }

    [Fact]
    public void PessoaFormModel_ShouldFail_WhenIdadeOutOfRange()
    {
        var model = new PessoaFormModel { Nome = "Maria", Idade = 200 };

        var results = Validate(model);

        Assert.Contains(results, r => r.ErrorMessage == "A idade deve estar entre 0 e 150 anos.");
    }

    [Fact]
    public void CategoriaFormModel_ShouldFail_WhenNomeExceedsLimit()
    {
        var model = new CategoriaFormModel
        {
            Nome = new string('A', 51),
            Tipo = "Despesa"
        };

        var results = Validate(model);

        Assert.Contains(results, r => r.ErrorMessage == "O nome deve ter no maximo 50 caracteres.");
    }

    [Fact]
    public void TransacaoFormModel_ShouldFail_WhenPessoaAndCategoriaAreNotSelected()
    {
        var model = new TransacaoFormModel
        {
            Descricao = "Compra",
            Valor = "10,00",
            Tipo = "Despesa",
            Data = "2026-02-20",
            PessoaId = 0,
            CategoriaId = 0
        };

        var results = Validate(model);

        Assert.Contains(results, r => r.ErrorMessage == "Selecione uma pessoa.");
        Assert.Contains(results, r => r.ErrorMessage == "Selecione uma categoria.");
    }

    [Fact]
    public void TransacaoFormModel_ShouldPass_WhenModelIsValid()
    {
        var model = new TransacaoFormModel
        {
            Descricao = "Salario",
            Valor = "5.000,00",
            Tipo = "Receita",
            Data = "2026-02-20",
            PessoaId = 1,
            CategoriaId = 1
        };

        var results = Validate(model);

        Assert.Empty(results);
    }

    private static List<ValidationResult> Validate(object model)
    {
        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();
        Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);
        return validationResults;
    }
}
