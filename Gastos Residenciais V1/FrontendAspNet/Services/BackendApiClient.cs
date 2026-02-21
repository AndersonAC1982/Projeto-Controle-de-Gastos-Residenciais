using System.Net.Http.Json;
using System.Text.Json;
using FrontendAspNet.Models;

namespace FrontendAspNet.Services;

public class BackendApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public BackendApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("BackendApi");
    }

    public Task<List<PessoaDto>> GetPessoasAsync(CancellationToken cancellationToken = default) =>
        GetListAsync<PessoaDto>("pessoas", cancellationToken);

    public Task CreatePessoaAsync(PessoaDto pessoa, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, "pessoas", new { nome = pessoa.Nome, idade = pessoa.Idade }, cancellationToken);

    public Task UpdatePessoaAsync(int id, PessoaDto pessoa, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Put, $"pessoas/{id}", new { id, nome = pessoa.Nome, idade = pessoa.Idade }, cancellationToken);

    public Task DeletePessoaAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Delete, $"pessoas/{id}", body: null, cancellationToken);

    public Task<List<CategoriaDto>> GetCategoriasAsync(CancellationToken cancellationToken = default) =>
        GetListAsync<CategoriaDto>("categorias", cancellationToken);

    public Task CreateCategoriaAsync(CategoriaDto categoria, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, "categorias", new { nome = categoria.Nome, tipo = categoria.Tipo }, cancellationToken);

    public Task UpdateCategoriaAsync(int id, CategoriaDto categoria, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Put, $"categorias/{id}", new { id, nome = categoria.Nome, tipo = categoria.Tipo }, cancellationToken);

    public Task DeleteCategoriaAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Delete, $"categorias/{id}", body: null, cancellationToken);

    public Task<List<TransacaoDto>> GetTransacoesAsync(CancellationToken cancellationToken = default) =>
        GetListAsync<TransacaoDto>("transacoes", cancellationToken);

    public Task CreateTransacaoAsync(TransacaoInputDto transacao, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, "transacoes", transacao, cancellationToken);

    public Task UpdateTransacaoAsync(int id, TransacaoInputDto transacao, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Put, $"transacoes/{id}", transacao, cancellationToken);

    public Task DeleteTransacaoAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Delete, $"transacoes/{id}", body: null, cancellationToken);

    public Task<List<RelatorioPessoaDto>> GetRelatorioPessoasAsync(CancellationToken cancellationToken = default) =>
        GetListAsync<RelatorioPessoaDto>("relatorios/pessoas", cancellationToken);

    public Task<List<RelatorioCategoriaDto>> GetRelatorioCategoriasAsync(CancellationToken cancellationToken = default) =>
        GetListAsync<RelatorioCategoriaDto>("relatorios/categorias", cancellationToken);

    private async Task<List<T>> GetListAsync<T>(string path, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(path, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        var data = await response.Content.ReadFromJsonAsync<List<T>>(JsonOptions, cancellationToken);
        return data ?? [];
    }

    private async Task SendAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var error = await ParseErrorMessageAsync(response, cancellationToken);
        throw new InvalidOperationException(error);
    }

    private static async Task<string> ParseErrorMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var fallbackMessage = $"Erro na API ({(int)response.StatusCode}).";
        var raw = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return fallbackMessage;
        }

        try
        {
            using var document = JsonDocument.Parse(raw);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("message", out var messageElement) && messageElement.ValueKind == JsonValueKind.String)
                {
                    return messageElement.GetString() ?? fallbackMessage;
                }

                if (root.TryGetProperty("title", out var titleElement) && titleElement.ValueKind == JsonValueKind.String)
                {
                    return titleElement.GetString() ?? fallbackMessage;
                }

                if (root.TryGetProperty("errors", out var errorsElement) && errorsElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var property in errorsElement.EnumerateObject())
                    {
                        if (property.Value.ValueKind == JsonValueKind.Array && property.Value.GetArrayLength() > 0)
                        {
                            return property.Value[0].GetString() ?? fallbackMessage;
                        }
                    }
                }
            }
            else if (root.ValueKind == JsonValueKind.String)
            {
                return root.GetString() ?? fallbackMessage;
            }
        }
        catch (JsonException)
        {
            // Ignore parse errors and return the raw payload below.
        }

        return raw.Trim('"');
    }
}
