# NewsSignal · Musterlösung

Das [Startprojekt](https://github.com/forsti0506/genai-engineering-course/tree/mcp-start) enthält die Übung. Hier folgt ein Coding-Agent dem Ablauf in [AGENTS.md](AGENTS.md). Zum Ausführen der C#-App genügt das .NET 10 SDK. Beim ersten Build lädt NuGet das MCP-SDK.

```sh
git clone -b musterloesung https://github.com/forsti0506/genai-engineering-course.git
cd genai-engineering-course
dotnet run -- ABL
dotnet run -- ABL --belege
```

```text
ABL | NEGATIV
ABL | NEGATIV | N1/R1, N2/R2
```

N1 meldet einen Gewinnanstieg (+1 nach R1). N2 meldet mehr Kreditausfälle (−2 nach R2). Die fiktive Alpenblick Bank erhält ein negatives Signal.

## So arbeitet die Factory

| Station | Entscheidung |
| --- | --- |
| [OpenSpec](openspec/specs/news-signal/spec.md) | Welche Ausgabe erwarten wir? |
| [Review](review.md) | Welche Abweichung lässt sich reproduzieren? |
| [Orchestrator](AGENTS.md) | Nachbessern oder nach spätestens drei Runden stoppen? |
| [Evals](evals.md) | Welche Fälle sichern die Änderung ab? |

Für eine Probe im Agenten reicht der Auftrag „Prüfe die Beleganzeige anhand von `AGENTS.md` und der aktuellen Spec. Ändere keine Dateien.“ Die beiden abgeschlossenen Changes liegen im [OpenSpec-Archiv](openspec/changes/archive).

## Beispiel für das Review

Der [Übungspatch](probe/signal.patch) gehört zum Startcode. Er liefert für TNO fälschlich `NEUTRAL`, weil auch eine leere Liste die Summe null hat. [BestimmeSignal](Program.cs) prüft zuerst, ob es überhaupt Treffer gibt. Das Ergebnis ist wieder `TNO | KEINE BEWERTUNG`.

## Woher kommen die Meldungen?

Die App startet einen separaten [MCP-Server](NewsMcp.cs) über stdio. Dessen Tool `fetch_news` liest [fiktive Meldungen](news.json). Die [Hausregeln](Hausregeln.cs) vergeben die Punkte. Bei einem MCP-Fehler bleibt stdout leer.

In Bash zeigt `NEWS_MCP_TRACE=1 dotnet run -- ABL` den Aufruf und die Trefferzahl. In PowerShell setzt ihr vor dem Start `$env:NEWS_MCP_TRACE = "1"`.
