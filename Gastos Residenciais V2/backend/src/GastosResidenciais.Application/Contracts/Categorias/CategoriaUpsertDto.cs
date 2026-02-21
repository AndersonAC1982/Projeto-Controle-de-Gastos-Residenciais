namespace GastosResidenciais.Application.Contracts.Categorias;

public sealed record CategoriaUpsertDto(
    string Nome,
    string Tipo
);