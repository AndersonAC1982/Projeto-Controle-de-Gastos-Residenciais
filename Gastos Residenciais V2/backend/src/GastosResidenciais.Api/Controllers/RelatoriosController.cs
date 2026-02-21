using GastosResidenciais.Application.Contracts.Relatorios;
using GastosResidenciais.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GastosResidenciais.Api.Controllers;

[ApiController]
[Route("api/relatorios")]
public sealed class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _relatorioService;

    public RelatoriosController(IRelatorioService relatorioService)
    {
        _relatorioService = relatorioService;
    }

    [HttpGet("pessoas")]
    public async Task<ActionResult<IReadOnlyList<RelatorioPessoaDto>>> ObterPorPessoa(CancellationToken cancellationToken)
    {
        var dados = await _relatorioService.ObterTotaisPorPessoaAsync(cancellationToken);
        return Ok(dados);
    }

    [HttpGet("categorias")]
    public async Task<ActionResult<IReadOnlyList<RelatorioCategoriaDto>>> ObterPorCategoria(CancellationToken cancellationToken)
    {
        var dados = await _relatorioService.ObterTotaisPorCategoriaAsync(cancellationToken);
        return Ok(dados);
    }
}