# AI Factory mit NewsSignal

NewsSignal ist ein kleines C#-Modul, das fiktive Börsenmeldungen bewertet. Ihr baut die Factory in Markdown und setzt damit am Ende ein neues Feature um.

## Lokal starten

Ihr braucht Git und das .NET 10 SDK. Beim ersten Start lädt NuGet das C#-SDK für MCP.

```sh
git clone https://github.com/forsti0506/genai-engineering-course.git
cd genai-engineering-course
dotnet run -- ABL
```

| Kürzel | Fiktive Firma | Erwartete Ausgabe |
| --- | --- | --- |
| ABL | Alpenblick Bank | `ABL \| NEGATIV` |
| HFW | Hafenwerk | `HFW \| POSITIV` |
| TNO | Technova | `TNO \| KEINE BEWERTUNG` |

Probiert auch `dotnet run -- HFW` und `dotnet run -- TNO`.

### Woher kommen die Meldungen?

Die C#-App startet einen lokalen [MCP-Server](NewsMcp.cs) über stdio. Nur dessen Tool `fetch_news` liest die fiktiven [Meldungen](news.json). Die [Hausregeln](Hausregeln.cs) vergeben die Punkte. Wenn der Abruf scheitert, bricht die App ab.

Mit `NEWS_MCP_TRACE=1 dotnet run -- ABL` zeigt Bash den tatsächlichen Aufruf und die Trefferzahl. In PowerShell setzt ihr vorher `$env:NEWS_MCP_TRACE = "1"` und startet dann `dotnet run -- ABL`.

## 1 · OpenSpec integrieren

Für die Übungen braucht ihr einen Coding-Agenten und Node.js ab 22.20. Installiert die OpenSpec-CLI, falls sie fehlt.

```sh
npm install -g @fission-ai/openspec@2.4.1
openspec init
```

Wählt euren Agenten und startet ihn neu. Erstellt den Change `signal-auslagern`. Die Berechnung soll in eine eigene Methode. Haltet fest, welche Ausgaben gleich bleiben müssen. Lasst den Code noch unverändert.

## 2 · Review einrichten

Normalerweise setzt jetzt ein Agent die Tasks eures Changes um (OpenSpec *apply*). In dieser Übung ersetzt ein fertiger Patch diesen Schritt. So prüfen alle Teams denselben Diff, und ihr könnt eure Reviews vergleichen. Spielt den Vorschlag einmal ein.

```sh
git apply --check probe/signal.patch
git apply probe/signal.patch
git diff -- Program.cs
```

**Warum ein eigener Reviewer?** Ein Standardreview kann Fehler finden. Mit einer eigenen Rolle legt ihr fest, welche Fachregel bei jeder Änderung geprüft wird und welcher Befund die Freigabe stoppt.

1. Lasst den Diff in einer frischen Sitzung mit einem allgemeinen Review gegen den OpenSpec-Auftrag prüfen.
2. Schreibt `agents/reviewer.md`. Fordert Fundstelle, Eingabe, Soll, Ist und Auswirkung. Legt fest, wann `STOPP` gilt.
3. Gebt denselben Diff und Auftrag einer zweiten frischen Sitzung mit eurer Rolle. Könnt ihr aus beiden Antworten dieselbe Freigabeentscheidung ableiten?

Bewahrt den Vorschlag für Station 3 auf. Der Ordner `agents/` ist unsere Projektkonvention: Kein Agent liest ihn automatisch. Verweist darauf, zum Beispiel aus `AGENTS.md`, oder übergebt die Datei ausdrücklich.

## 3 · Ablauf steuern

Verweist in `AGENTS.md` auf `agents/orchestrator.md`. Die Hauptsitzung übergibt einem neuen Subagenten ausdrücklich `agents/reviewer.md` und den Auftrag. Eine getrennte Sitzung geht auch. Korrigiert den Vorschlag, prüft erneut und übergebt nach spätestens drei erfolglosen Runden ans Team.

## 4 · Evals ergänzen (optional)

Legt in `agents/evaluator.md` Eingaben und Sollwerte fest. Lasst Review und Evals parallel auf demselben Stand laufen. Erkennt der Evaluator den Unterschied zwischen Vorschlag und Korrektur?

**Zum Abschluss jeder Station** zeigt ihr einem anderen Team ein Ergebnis, holt Feedback ein und bessert nach. Den Feature-Auftrag bekommt ihr um 16.00 Uhr.

[OpenSpec](https://github.com/Fission-AI/OpenSpec#quick-start) · [AGENTS.md](https://agents.md/) · [Codex mit Ollama](https://docs.ollama.com/integrations/codex)
