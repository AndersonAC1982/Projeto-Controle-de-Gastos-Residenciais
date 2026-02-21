using GastosResidenciais.Application.Contracts.Transacoes;
using GastosResidenciais.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GastosResidenciais.Api.Controllers;

[ApiController]
[Route("api/transacoes")]
public sealed class TransacoesController : ControllerBase
{
    private readonly ITransacaoService _transacaoService;

    public TransacoesController(ITransacaoService transacaoService)
    {
        _transacaoService = transacaoService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TransacaoDto>>> ObterTodas(CancellationToken cancellationToken)
    {
        var transacoes = await _transacaoService.ObterTodasAsync(cancellationToken);
        return Ok(transacoes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransacaoDto>> ObterPorId(int id, CancellationToken cancellationToken)
    {
        var transacao = await _transacaoService.ObterPorIdAsync(id, cancellationToken);
        return Ok(transacao);
    }

    [HttpPost]
    public async Task<ActionResult<TransacaoDto>> Criar([FromBody] TransacaoUpsertDto dto, CancellationToken cancellationToken)
    {
        var criada = await _transacaoService.CriarAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] TransacaoUpsertDto dto, CancellationToken cancellationToken)
    {
        await _transacaoService.AtualizarAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        await _transacaoService.ExcluirAsync(id, cancellationToken);
        return NoContent();
    }
}