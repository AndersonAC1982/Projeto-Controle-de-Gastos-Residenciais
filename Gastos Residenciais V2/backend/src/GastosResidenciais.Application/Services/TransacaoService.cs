using GastosResidenciais.Application.Contracts.Transacoes;
using GastosResidenciais.Application.Exceptions;
using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Application.Interfaces.Services;
using GastosResidenciais.Domain.Entities;
using GastosResidenciais.Domain.Enums;

namespace GastosResidenciais.Application.Services;

public sealed class TransacaoService : ITransacaoService
{
    private readonly ITransacaoRepository _transacaoRepository;
    private readonly IPessoaRepository _pessoaRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public TransacaoService(
        ITransacaoRepository transacaoRepository,
        IPessoaRepository pessoaRepository,
        ICategoriaRepository categoriaRepository)
    {
        _transacaoRepository = transacaoRepository;
        _pessoaRepository = pessoaRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IReadOnlyList<TransacaoDto>> ObterTodasAsync(CancellationToken cancellationToken = default)
    {
        var transacoes = await _transacaoRepository.ObterTodasComRelacionamentosAsync(cancellationToken);
        return transacoes.Select(Map).ToList();
    }

    public async Task<TransacaoDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var transacao = await _transacaoRepository.ObterPorIdComRelacionamentosAsync(id, cancellationToken);
        if (transacao is null)
        {
            throw new AppException("Transacao nao encontrada.", 404);
        }

        return Map(transacao);
    }

    public async Task<TransacaoDto> CriarAsync(TransacaoUpsertDto dto, CancellationToken cancellationToken = default)
    {
        var (tipo, pessoa, categoria) = await ValidarEResolverDependenciasAsync(dto, cancellationToken);

        var transacao = new Transacao
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Tipo = tipo,
            Data = dto.Data.ToDateTime(TimeOnly.MinValue),
            PessoaId = pessoa.Id,
            CategoriaId = categoria.Id
        };

        var criada = await _transacaoRepository.CriarAsync(transacao, cancellationToken);
        var detalhada = await _transacaoRepository.ObterPorIdComRelacionamentosAsync(criada.Id, cancellationToken);

        if (detalhada is null)
        {
            throw new AppException("Falha ao carregar transacao criada.", 500);
        }

        return Map(detalhada);
    }

    public async Task AtualizarAsync(int id, TransacaoUpsertDto dto, CancellationToken cancellationToken = default)
    {
        var existente = await _transacaoRepository.ObterPorIdAsync(id, cancellationToken);
        if (existente is null)
        {
            throw new AppException("Transacao nao encontrada.", 404);
        }

        var (tipo, pessoa, categoria) = await ValidarEResolverDependenciasAsync(dto, cancellationToken);

        existente.Descricao = dto.Descricao.Trim();
        existente.Valor = dto.Valor;
        existente.Tipo = tipo;
        existente.Data = dto.Data.ToDateTime(TimeOnly.MinValue);
        existente.PessoaId = pessoa.Id;
        existente.CategoriaId = categoria.Id;

        await _transacaoRepository.AtualizarAsync(existente, cancellationToken);
    }

    public async Task ExcluirAsync(int id, CancellationToken cancellationToken = default)
    {
        var existente = await _transacaoRepository.ObterPorIdAsync(id, cancellationToken);
        if (existente is null)
        {
            throw new AppException("Transacao nao encontrada.", 404);
        }

        await _transacaoRepository.ExcluirAsync(existente, cancellationToken);
    }

    private async Task<(TipoTransacao Tipo, Pessoa Pessoa, Categoria Categoria)> ValidarEResolverDependenciasAsync(
        TransacaoUpsertDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Descricao))
        {
            throw new AppException("Descricao e obrigatoria.");
        }

        if (dto.Descricao.Trim().Length > 200)
        {
            throw new AppException("Descricao deve ter no maximo 200 caracteres.");
        }

        if (dto.Valor <= 0)
        {
            throw new AppException("Valor deve ser maior que zero.");
        }

        if (dto.Data == default)
        {
            throw new AppException("Data e obrigatoria.");
        }

        var tipo = TipoTransacaoParser.Parse(dto.Tipo);

        var pessoa = await _pessoaRepository.ObterPorIdAsync(dto.PessoaId, cancellationToken);
        if (pessoa is null)
        {
            throw new AppException("Pessoa nao encontrada.", 404);
        }

        var categoria = await _categoriaRepository.ObterPorIdAsync(dto.CategoriaId, cancellationToken);
        if (categoria is null)
        {
            throw new AppException("Categoria nao encontrada.", 404);
        }

        if (categoria.Tipo != tipo)
        {
            throw new AppException("Categoria deve ter o mesmo tipo da transacao.");
        }

        if (pessoa.EhMenorDeIdade && tipo == TipoTransacao.Receita)
        {
            throw new AppException("Menores de 18 anos nao podem registrar receita.");
        }

        return (tipo, pessoa, categoria);
    }

    private static TransacaoDto Map(Transacao transacao)
        => new(
            transacao.Id,
            transacao.Descricao,
            transacao.Valor,
            TipoTransacaoParser.ToApiString(transacao.Tipo),
            DateOnly.FromDateTime(transacao.Data),
            transacao.PessoaId,
            transacao.Pessoa?.Nome ?? string.Empty,
            transacao.CategoriaId,
            transacao.Categoria?.Nome ?? string.Empty,
            transacao.DataCriacao
        );
}