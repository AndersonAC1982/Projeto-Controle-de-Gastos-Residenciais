using GastosResidenciais.Application.Contracts.Pessoas;
using GastosResidenciais.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GastosResidenciais.Api.Controllers;

[ApiController]
[Route("api/pessoas")]
public sealed class PessoasController : ControllerBase
{
    private readonly IPessoaService _pessoaService;

    public PessoasController(IPessoaService pessoaService)
    {
        _pessoaService = pessoaService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PessoaDto>>> ObterTodas(CancellationToken cancellationToken)
    {
        var pessoas = await _pessoaService.ObterTodasAsync(cancellationToken);
        return Ok(pessoas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PessoaDto>> ObterPorId(int id, CancellationToken cancellationToken)
    {
        var pessoa = await _pessoaService.ObterPorIdAsync(id, cancellationToken);
        return Ok(pessoa);
    }

    [HttpPost]
    public async Task<ActionResult<PessoaDto>> Criar([FromBody] PessoaUpsertDto dto, CancellationToken cancellationToken)
    {
        var criada = await _pessoaService.CriarAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] PessoaUpsertDto dto, CancellationToken cancellationToken)
    {
        await _pessoaService.AtualizarAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        await _pessoaService.ExcluirAsync(id, cancellationToken);
        return NoContent();
    }
}