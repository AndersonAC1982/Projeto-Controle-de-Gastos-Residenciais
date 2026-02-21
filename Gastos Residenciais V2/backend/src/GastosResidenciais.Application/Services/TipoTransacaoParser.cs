using GastosResidenciais.Application.Exceptions;
using GastosResidenciais.Domain.Enums;

namespace GastosResidenciais.Application.Services;

internal static class TipoTransacaoParser
{
    public static TipoTransacao Parse(string? tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
        {
            throw new AppException("Tipo e obrigatorio.");
        }

        if (tipo.Equals("Receita", StringComparison.OrdinalIgnoreCase))
        {
            return TipoTransacao.Receita;
        }

        if (tipo.Equals("Despesa", StringComparison.OrdinalIgnoreCase))
        {
            return TipoTransacao.Despesa;
        }

        throw new AppException("Tipo deve ser Receita ou Despesa.");
    }

    public static string ToApiString(TipoTransacao tipo)
        => tipo == TipoTransacao.Receita ? "Receita" : "Despesa";
}