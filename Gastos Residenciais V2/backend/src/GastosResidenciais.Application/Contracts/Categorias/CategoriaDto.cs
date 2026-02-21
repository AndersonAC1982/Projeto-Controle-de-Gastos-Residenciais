namespace GastosResidenciais.Application.Contracts.Categorias;

public sealed record CategoriaDto(
    int Id,
    string Nome,
    string Tipo,
    DateTime DataCriacao
);