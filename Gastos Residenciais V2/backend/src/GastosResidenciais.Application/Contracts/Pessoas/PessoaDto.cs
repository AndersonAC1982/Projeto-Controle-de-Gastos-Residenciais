namespace GastosResidenciais.Application.Contracts.Pessoas;

public sealed record PessoaDto(
    int Id,
    string Nome,
    int Idade,
    DateTime DataCriacao
);