using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string ArquivoBanco = "links.json";

// Carrega os links salvos no arquivo (ou cria um dicionário vazio se o arquivo ainda não existir)
var links = File.Exists(ArquivoBanco)
    ? JsonSerializer.Deserialize<Dictionary<string, LinkInfo>>(await File.ReadAllTextAsync(ArquivoBanco)) ?? new()
    : new Dictionary<string,   LinkInfo>();


async Task SalvarNoDiscoAsync()
{
    var json = JsonSerializer.Serialize(links, new JsonSerializerOptions { WriteIndented = true });
    await File.WriteAllTextAsync(ArquivoBanco, json);
}

// 1. ROTA POST: Encurta uma URL nova
app.MapPost("/encurtar", async (EncurtarRequest request, HttpContext context) =>
{
    // Valida se o texto enviado realmente é uma URL válida (http:// ou https://)
    if (!Uri.TryCreate(request.UrlOriginal, UriKind.Absolute, out _))
        return Results.BadRequest(new { Erro = "URL inválida. Certifique-se de incluir http:// ou https://." });

    //gera um codigo aleatório de 6 caracteres para a URL encurtada
    string codigo = Guid.NewGuid().ToString("N")[..6];

    links[codigo] = new LinkInfo(request.UrlOriginal, Cliques:0, CriadoEm: DateTime.UtcNow);
    await  SalvarNoDiscoAsync();

    //Monta a URL completa usando o endereço atual do servidor
    var urlCurta = $"{context.Request.Scheme}://{context.Request.Host}{codigo}";

    return Results.Created($"/{codigo}", new { UrlCurta = urlCurta });
});

//2 rota get acessa o link e joga o navegador para o destino 
app.MapGet("/{codigo}", async (string codigo) =>
{
    if (!links.TryGetValue(codigo, out var info))
        return Results.NotFound("link não encontrado.");

    links[codigo] = info with { Cliques = info.Cliques + 1 };
    await SalvarNoDiscoAsync();

    return Results.Redirect(info.UrlOriginal);

});

//3 rota get consulta cliques
app.MapGet("/status/{codigo}", (string codigo) =>
{
    if (!links.TryGetValue(codigo, out var info))
        return Results.NotFound("link não encontrado.");

    return Results.Ok(new { info.UrlOriginal, info.Cliques, info.CriadoEm });
});

app.Run();

//Modelos de dados
record EncurtarRequest(string UrlOriginal);
record LinkInfo(string UrlOriginal, int Cliques, DateTime CriadoEm);