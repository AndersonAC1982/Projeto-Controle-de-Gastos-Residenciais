namespace GastosResidenciais.Application.Contracts.Relatorios;

public sealed record RelatorioCategoriaDto(
    int CategoriaId,
    string CategoriaNome,
    string Tipo,
    decimal Total
);