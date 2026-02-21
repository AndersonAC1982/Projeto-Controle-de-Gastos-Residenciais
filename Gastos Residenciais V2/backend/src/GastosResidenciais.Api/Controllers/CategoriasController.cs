using GastosResidenciais.Application.Contracts.Categorias;
using GastosResidenciais.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GastosResidenciais.Api.Controllers;

[ApiController]
[Route("api/categorias")]
public sealed class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> ObterTodas(CancellationToken cancellationToken)
    {
        var categorias = await _categoriaService.ObterTodasAsync(cancellationToken);
        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> ObterPorId(int id, CancellationToken cancellationToken)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id, cancellationToken);
        return Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Criar([FromBody] CategoriaUpsertDto dto, CancellationToken cancellationToken)
    {
        var criada = await _categoriaService.CriarAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] CategoriaUpsertDto dto, CancellationToken cancellationToken)
    {
        await _categoriaService.AtualizarAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        await _categoriaService.ExcluirAsync(id, cancellationToken);
        return NoContent();
    }
}