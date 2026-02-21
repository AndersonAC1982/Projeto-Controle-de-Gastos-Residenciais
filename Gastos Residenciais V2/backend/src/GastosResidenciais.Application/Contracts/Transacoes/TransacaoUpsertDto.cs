namespace GastosResidenciais.Application.Contracts.Transacoes;

public sealed record TransacaoUpsertDto(
    string Descricao,
    decimal Valor,
    string Tipo,
    DateOnly Data,
    int PessoaId,
    int CategoriaId
);