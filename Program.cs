if (args.Length != 1)
{
    Console.Error.WriteLine("Bitte genau ein Kürzel angeben, z. B. dotnet run -- ABL");
    return 2;
}

// Fiktive Meldungen mit dem Punktwert der jeweils passenden Hausregel.
Meldung[] meldungen =
[
    new("ABL", "N1", "Gewinn steigt",            "R1",  1),
    new("ABL", "N2", "Kreditausfälle steigen",   "R2", -2),
    new("HFW", "N3", "Auftragseingang wächst",   "R3",  1)
];

string kuerzel = args[0].Trim().ToUpperInvariant();
var treffer = meldungen.Where(m => m.Firma == kuerzel).ToArray();
int punkte = treffer.Sum(m => m.Punkte);
string signal = treffer.Length == 0 ? "KEINE BEWERTUNG" : punkte switch
{
    > 0 => "POSITIV",
    < 0 => "NEGATIV",
    _   => "NEUTRAL"
};

Console.WriteLine($"{kuerzel} | {signal}");
return 0;

record Meldung(string Firma, string Quelle, string Titel, string Regel, int Punkte);
