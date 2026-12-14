if (args is ["--mcp-server"])
{
    await NewsMcp.ServerStartenAsync();
    return 0;
}

string kuerzel = args.FirstOrDefault()?.Trim().ToUpperInvariant() ?? "";
bool mitBelegen = args is [_, "--belege"];
if ((!mitBelegen && args.Length != 1) || kuerzel.Length == 0 || !kuerzel.All(char.IsAsciiLetterOrDigit))
{
    Console.Error.WriteLine("Aufruf: dotnet run -- ABL [--belege]");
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

string signal = BestimmeSignal(treffer);
string ausgabe = $"{kuerzel} | {signal}";
if (mitBelegen && treffer.Length > 0)
{
    var belege = treffer.Select(t => $"{t.Quelle}/{t.Regel}");
    ausgabe += " | " + string.Join(", ", belege);
}
Console.WriteLine(ausgabe);
return 0;

static string BestimmeSignal(Treffer[] treffer)
{
    if (treffer.Length == 0) return "KEINE BEWERTUNG";

    return treffer.Sum(m => m.Punkte) switch
    {
        > 0 => "POSITIV",
        < 0 => "NEGATIV",
        _   => "NEUTRAL"
    };
}
