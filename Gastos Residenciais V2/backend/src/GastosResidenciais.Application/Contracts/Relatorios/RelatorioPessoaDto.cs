namespace GastosResidenciais.Application.Contracts.Relatorios;

public sealed record RelatorioPessoaDto(
    int PessoaId,
    string PessoaNome,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal Saldo
);