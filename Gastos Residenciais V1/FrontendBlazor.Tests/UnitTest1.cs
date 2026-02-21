using FrontendBlazor.Services;

namespace FrontendBlazor.Tests;

public class MasksTests
{
    [Fact]
    public void FormatCurrency_ShouldReturnPtBrCurrency()
    {
        var result = Masks.FormatCurrency(1234.56m);

        Assert.StartsWith("R$", result);
        Assert.Contains("1.234,56", result);
    }

    [Fact]
    public void MaskCurrency_ShouldApplyCurrencyMask()
    {
        var result = Masks.MaskCurrency("123456");

        Assert.StartsWith("R$", result);
        Assert.Contains("1.234,56", result);
    }

    [Fact]
    public void MaskCurrency_ShouldReturnEmpty_WhenInputHasNoDigits()
    {
        var result = Masks.MaskCurrency("abc");

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void UnmaskCurrency_ShouldParseCurrencyTextToDecimal()
    {
        var result = Masks.UnmaskCurrency("R$ 1.234,56");

        Assert.Equal(1234.56m, result);
    }
}
