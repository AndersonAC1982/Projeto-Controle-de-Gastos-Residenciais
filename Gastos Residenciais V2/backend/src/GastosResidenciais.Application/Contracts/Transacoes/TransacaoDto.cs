namespace GastosResidenciais.Application.Contracts.Transacoes;

public sealed record TransacaoDto(
    int Id,
    string Descricao,
    decimal Valor,
    string Tipo,
    DateOnly Data,
    int PessoaId,
    string PessoaNome,
    int CategoriaId,
    string CategoriaNome,
    DateTime DataCriacao
);