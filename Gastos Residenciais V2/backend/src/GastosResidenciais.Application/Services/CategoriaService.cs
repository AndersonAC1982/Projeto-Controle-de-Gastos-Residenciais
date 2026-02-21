using GastosResidenciais.Application.Contracts.Categorias;
using GastosResidenciais.Application.Exceptions;
using GastosResidenciais.Application.Interfaces.Repositories;
using GastosResidenciais.Application.Interfaces.Services;
using GastosResidenciais.Domain.Entities;

namespace GastosResidenciais.Application.Services;

public sealed class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IReadOnlyList<CategoriaDto>> ObterTodasAsync(CancellationToken cancellationToken = default)
    {
        var categorias = await _categoriaRepository.ObterTodasAsync(cancellationToken);
        return categorias.Select(Map).ToList();
    }

    public async Task<CategoriaDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(id, cancellationToken);
        if (categoria is null)
        {
            throw new AppException("Categoria nao encontrada.", 404);
        }

        return Map(categoria);
    }

    public async Task<CategoriaDto> CriarAsync(CategoriaUpsertDto dto, CancellationToken cancellationToken = default)
    {
        Validar(dto);

        var tipo = TipoTransacaoParser.Parse(dto.Tipo);

        var nome = dto.Nome.Trim();
        if (await _categoriaRepository.ExistePorNomeAsync(nome, null, cancellationToken))
        {
            throw new AppException("Ja existe uma categoria com esse nome.", 409);
        }

        var categoria = new Categoria
        {
            Nome = nome,
            Tipo = tipo
        };

        var criada = await _categoriaRepository.CriarAsync(categoria, cancellationToken);
        return Map(criada);
    }

    public async Task AtualizarAsync(int id, CategoriaUpsertDto dto, CancellationToken cancellationToken = default)
    {
        Validar(dto);

        var categoria = await _categoriaRepository.ObterPorIdAsync(id, cancellationToken);
        if (categoria is null)
        {
            throw new AppException("Categoria nao encontrada.", 404);
        }

        var nome = dto.Nome.Trim();
        if (await _categoriaRepository.ExistePorNomeAsync(nome, id, cancellationToken))
        {
            throw new AppException("Ja existe uma categoria com esse nome.", 409);
        }

        categoria.Nome = nome;
        categoria.Tipo = TipoTransacaoParser.Parse(dto.Tipo);

        await _categoriaRepository.AtualizarAsync(categoria, cancellationToken);
    }

    public async Task ExcluirAsync(int id, CancellationToken cancellationToken = default)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(id, cancellationToken);
        if (categoria is null)
        {
            throw new AppException("Categoria nao encontrada.", 404);
        }

        if (await _categoriaRepository.PossuiTransacoesAsync(id, cancellationToken))
        {
            throw new AppException("Categoria possui transacoes vinculadas e nao pode ser removida.", 409);
        }

        await _categoriaRepository.ExcluirAsync(categoria, cancellationToken);
    }

    private static void Validar(CategoriaUpsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            throw new AppException("O nome da categoria e obrigatorio.");
        }

        if (dto.Nome.Trim().Length > 50)
        {
            throw new AppException("O nome da categoria deve ter no maximo 50 caracteres.");
        }
    }

    private static CategoriaDto Map(Categoria categoria)
        => new(
            categoria.Id,
            categoria.Nome,
            TipoTransacaoParser.ToApiString(categoria.Tipo),
            categoria.DataCriacao
        );
}