using System.Net.Http.Json;
using FrontendBlazor.Models;

namespace FrontendBlazor.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private const string BasePath = "api";

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Pessoa>> GetPessoasAsync(CancellationToken ct = default)
    {
        var list = await _http.GetFromJsonAsync<List<Pessoa>>($"{BasePath}/pessoas", ct);
        return list ?? new List<Pessoa>();
    }

    public async Task CreatePessoaAsync(Pessoa pessoa, CancellationToken ct = default)
    {
        await _http.PostAsJsonAsync($"{BasePath}/pessoas", new { nome = pessoa.Nome, idade = pessoa.Idade }, ct);
    }

    public async Task UpdatePessoaAsync(int id, Pessoa pessoa, CancellationToken ct = default)
    {
        await _http.PutAsJsonAsync($"{BasePath}/pessoas/{id}", new { id, nome = pessoa.Nome, idade = pessoa.Idade }, ct);
    }

    public async Task DeletePessoaAsync(int id, CancellationToken ct = default)
    {
        await _http.DeleteAsync($"{BasePath}/pessoas/{id}", ct);
    }

    public async Task<List<Categoria>> GetCategoriasAsync(CancellationToken ct = default)
    {
        var list = await _http.GetFromJsonAsync<List<Categoria>>($"{BasePath}/categorias", ct);
        return list ?? new List<Categoria>();
    }

    public async Task CreateCategoriaAsync(Categoria cat, CancellationToken ct = default)
    {
        await _http.PostAsJsonAsync($"{BasePath}/categorias", new { nome = cat.Nome, tipo = cat.Tipo }, ct);
    }

    public async Task UpdateCategoriaAsync(int id, Categoria cat, CancellationToken ct = default)
    {
        await _http.PutAsJsonAsync($"{BasePath}/categorias/{id}", new { id, nome = cat.Nome, tipo = cat.Tipo }, ct);
    }

    public async Task DeleteCategoriaAsync(int id, CancellationToken ct = default)
    {
        await _http.DeleteAsync($"{BasePath}/categorias/{id}", ct);
    }

    public async Task<List<Transacao>> GetTransacoesAsync(CancellationToken ct = default)
    {
        var list = await _http.GetFromJsonAsync<List<Transacao>>($"{BasePath}/transacoes", ct);
        return list ?? new List<Transacao>();
    }

    public async Task CreateTransacaoAsync(object dados, CancellationToken ct = default)
    {
        await _http.PostAsJsonAsync($"{BasePath}/transacoes", dados, ct);
    }

    public async Task UpdateTransacaoAsync(int id, object dados, CancellationToken ct = default)
    {
        await _http.PutAsJsonAsync($"{BasePath}/transacoes/{id}", dados, ct);
    }

    public async Task DeleteTransacaoAsync(int id, CancellationToken ct = default)
    {
        await _http.DeleteAsync($"{BasePath}/transacoes/{id}", ct);
    }

    public async Task<List<LinhaRelatorioPessoa>> GetRelatorioPessoasAsync(CancellationToken ct = default)
    {
        var list = await _http.GetFromJsonAsync<List<LinhaRelatorioPessoa>>($"{BasePath}/relatorios/pessoas", ct);
        return list ?? new List<LinhaRelatorioPessoa>();
    }

    public async Task<List<LinhaRelatorioCategoria>> GetRelatorioCategoriasAsync(CancellationToken ct = default)
    {
        var list = await _http.GetFromJsonAsync<List<LinhaRelatorioCategoria>>($"{BasePath}/relatorios/categorias", ct);
        return list ?? new List<LinhaRelatorioCategoria>();
    }
}
