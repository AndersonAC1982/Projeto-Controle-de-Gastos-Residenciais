namespace GastosResidenciais.Application.Contracts.Pessoas;

public sealed record PessoaUpsertDto(
    string Nome,
    int Idade
);