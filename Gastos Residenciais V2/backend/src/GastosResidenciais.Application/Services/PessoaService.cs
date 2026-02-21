using GastosResidenciais.Application.Contracts.Pessoas;
using GastosResidenciais.Application.Exceptions;
using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Application.Interfaces.Services;
using GastosResidenciais.Domain.Entities;

namespace GastosResidenciais.Application.Services;

public sealed class PessoaService : IPessoaService
{
    private readonly IPessoaRepository _pessoaRepository;

    public PessoaService(IPessoaRepository pessoaRepository)
    {
        _pessoaRepository = pessoaRepository;
    }

    public async Task<IReadOnlyList<PessoaDto>> ObterTodasAsync(CancellationToken cancellationToken = default)
    {
        var pessoas = await _pessoaRepository.ObterTodasAsync(cancellationToken);
        return pessoas.Select(Map).ToList();
    }

    public async Task<PessoaDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var pessoa = await _pessoaRepository.ObterPorIdAsync(id, cancellationToken);
        if (pessoa is null)
        {
            throw new AppException("Pessoa nao encontrada.", 404);
        }

        return Map(pessoa);
    }

    public async Task<PessoaDto> CriarAsync(PessoaUpsertDto dto, CancellationToken cancellationToken = default)
    {
        Validar(dto);

        var pessoa = new Pessoa
        {
            Nome = dto.Nome.Trim(),
            Idade = dto.Idade
        };

        var criada = await _pessoaRepository.CriarAsync(pessoa, cancellationToken);
        return Map(criada);
    }

    public async Task AtualizarAsync(int id, PessoaUpsertDto dto, CancellationToken cancellationToken = default)
    {
        Validar(dto);

        var pessoa = await _pessoaRepository.ObterPorIdAsync(id, cancellationToken);
        if (pessoa is null)
        {
            throw new AppException("Pessoa nao encontrada.", 404);
        }

        pessoa.Nome = dto.Nome.Trim();
        pessoa.Idade = dto.Idade;

        await _pessoaRepository.AtualizarAsync(pessoa, cancellationToken);
    }

    public async Task ExcluirAsync(int id, CancellationToken cancellationToken = default)
    {
        var pessoa = await _pessoaRepository.ObterPorIdAsync(id, cancellationToken);
        if (pessoa is null)
        {
            throw new AppException("Pessoa nao encontrada.", 404);
        }

        await _pessoaRepository.ExcluirAsync(pessoa, cancellationToken);
    }

    private static void Validar(PessoaUpsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            throw new AppException("O nome e obrigatorio.");
        }

        if (dto.Nome.Trim().Length > 200)
        {
            throw new AppException("O nome deve ter no maximo 200 caracteres.");
        }

        if (dto.Idade < 0 || dto.Idade > 150)
        {
            throw new AppException("A idade deve estar entre 0 e 150.");
        }
    }

    private static PessoaDto Map(Pessoa pessoa)
        => new(pessoa.Id, pessoa.Nome, pessoa.Idade, pessoa.DataCriacao);
}