using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Server;

record Nachricht(string Id, string Ticker, string Titel, string Ereignis);
record Feed(Nachricht[] Items);

static class NewsMcp
{
    private const string Tool = "fetch_news";

    // Der Client startet dasselbe Programm als eigenen MCP-Prozess.
    public static async Task<Nachricht[]> AbrufenAsync(string kuerzel)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var transport = new StdioClientTransport(new()
        {
            Name = "NewsSignal",
            Command = "dotnet",
            Arguments = [typeof(NewsMcp).Assembly.Location, "--mcp-server"]
        });
        await using var client = await McpClient.CreateAsync(transport, cancellationToken: deadline.Token);
        var antwort = await client.CallToolAsync(Tool, new Dictionary<string, object?> { ["ticker"] = kuerzel },
            cancellationToken: deadline.Token);

        if (antwort.IsError == true || antwort.StructuredContent is not { } daten)
            throw new InvalidDataException("fetch_news hat keine gültige Antwort geliefert.");

        var items = daten.Deserialize<Feed>(JsonSerializerOptions.Web)?.Items;
        if (items is null || items.Any(n => n is null || n.Ticker != kuerzel || string.IsNullOrWhiteSpace(n.Id)))
            throw new InvalidDataException("Ungültige Meldungen im MCP-Ergebnis.");

        if (Environment.GetEnvironmentVariable("NEWS_MCP_TRACE") == "1")
            Console.Error.WriteLine($"MCP {client.ServerInfo?.Name} · {Tool}({kuerzel}) · {items.Length} Treffer");

        return items;
    }

    public static async Task ServerStartenAsync()
    {
        var tool = McpServerTool.Create(FetchNews, new()
        {
            Name = Tool,
            Description = "Holt fiktive Meldungen für ein Aktienkürzel, z. B. ABL.",
            UseStructuredContent = true
        });
        var optionen = new McpServerOptions
        {
            ServerInfo = new() { Name = "Workshop-News", Version = "1.0" },
            ToolCollection = [tool]
        };
        await using var server = McpServer.Create(new StdioServerTransport(optionen), optionen);
        await server.RunAsync();
    }

    // Nur der Server liest den lokalen Feed. Die Hausregeln bleiben beim Client.
    private static Feed FetchNews(string ticker)
    {
        string pfad = Path.Combine(AppContext.BaseDirectory, "news.json");
        var alle = JsonSerializer.Deserialize<Nachricht[]>(File.ReadAllText(pfad), JsonSerializerOptions.Web)
                   ?? throw new InvalidDataException("Newsfeed fehlt.");
        if (alle.Any(n => n is null || string.IsNullOrWhiteSpace(n.Ticker) || string.IsNullOrWhiteSpace(n.Id)
                         || string.IsNullOrWhiteSpace(n.Titel) || string.IsNullOrWhiteSpace(n.Ereignis))
            || alle.Select(n => n.Id).Distinct().Count() != alle.Length)
            throw new InvalidDataException("Unvollständige Meldung oder doppelte Quelle.");

        string symbol = ticker.Trim().ToUpperInvariant();
        return new Feed(alle.Where(n => n.Ticker == symbol).ToArray());
    }
}
