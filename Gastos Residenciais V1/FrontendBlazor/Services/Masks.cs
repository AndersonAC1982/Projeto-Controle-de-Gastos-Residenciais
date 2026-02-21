using System.Globalization;

namespace FrontendBlazor.Services;

public static class Masks
{
    public static string FormatCurrency(decimal value)
    {
        return value.ToString("C", new CultureInfo("pt-BR"));
    }

    public static string MaskCurrency(string value)
    {
        var cleaned = new string(value.Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(cleaned)) return "";
        var number = decimal.Parse(cleaned) / 100;
        return FormatCurrency(number);
    }

    public static decimal UnmaskCurrency(string value)
    {
        var cleaned = value.Replace("R$", "").Replace(" ", "").Replace(".", "").Replace(",", ".");
        return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var n) ? n : 0;
    }
}
