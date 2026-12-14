record Treffer(string Quelle, string Regel, int Punkte);

// Fiktives Fachwissen der Bank. Nur bekannte Ereignisse werden bewertet.
static class Hausregeln
{
    public static Treffer Anwenden(Nachricht n) => n.Ereignis switch
    {
        "Gewinnanstieg"       => new(n.Id, "R1",  1),
        "MehrKreditausfälle"  => new(n.Id, "R2", -2),
        "MehrAufträge"        => new(n.Id, "R3",  1),
        _ => throw new InvalidDataException("Keine Hausregel für das Ereignis.")
    };
}
