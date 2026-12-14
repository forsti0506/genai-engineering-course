if (args is ["--mcp-server"])
{
    await NewsMcp.ServerStartenAsync();
    return 0;
}

string kuerzel = args.FirstOrDefault()?.Trim().ToUpperInvariant() ?? "";
if (args.Length != 1 || kuerzel.Length == 0 || !kuerzel.All(char.IsAsciiLetterOrDigit))
{
    Console.Error.WriteLine("Aufruf: dotnet run -- ABL");
    return 2;
}

Treffer[] treffer;
try
{
    var meldungen = await NewsMcp.AbrufenAsync(kuerzel);
    treffer = meldungen.Select(Hausregeln.Anwenden).ToArray();
}
catch (Exception fehler)
{
    Console.Error.WriteLine($"MCP-Abruf oder Auswertung fehlgeschlagen: {fehler.Message}");
    return 1;
}

int punkte = treffer.Sum(m => m.Punkte);
string signal = treffer.Length == 0 ? "KEINE BEWERTUNG" : punkte switch
{
    > 0 => "POSITIV",
    < 0 => "NEGATIV",
    _   => "NEUTRAL"
};

Console.WriteLine($"{kuerzel} | {signal}");
return 0;
