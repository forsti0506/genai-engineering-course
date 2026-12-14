# NewsSignal · Musterlösung

Das [Startprojekt](https://github.com/forsti0506/genai-engineering-course/tree/mcp-start) enthält die Übung. Für die Musterlösung braucht ihr das .NET 10 SDK. Beim ersten Build lädt NuGet das MCP-SDK.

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

## Factory ausprobieren

Öffnet im Projekt eine neue Sitzung mit eurem Coding-Agenten.

> Lies AGENTS.md. Prüfe die Beleganzeige gegen die aktuelle Spec. Übergib Review und Evals an zwei frische Subagents. Ändere keinen Code und warte auf beide Ergebnisse.

[AGENTS.md](AGENTS.md) ist der Einstieg. `agents/` ist unsere Projektkonvention. Die Hauptsitzung übergibt jeder Rolle ihre Markdown-Datei ausdrücklich. Ohne Subagents funktionieren die beiden Prüfaufträge auch in getrennten Sitzungen.

| Rolle | Aufgabe |
| --- | --- |
| [Orchestrator](agents/orchestrator.md) | Liest den [Auftrag](openspec/specs/news-signal/spec.md), delegiert und stoppt nach spätestens drei Prüfrunden. |
| [Reviewer](agents/reviewer.md) | Prüft die Fachregeln unabhängig und begründet jeden Blocker. |
| [Evaluator](agents/evaluator.md) | Führt die sechs Beispiele und Gegenproben aus. |

## Warum ein eigener Reviewer?

Ein Standardreview kann den Fehler im [Übungspatch](probe/signal.patch) ebenfalls finden. Mit der eigenen Rolle vereinbaren wir einmal, welche Fachregel immer geprüft wird, welcher Beleg zählt und wann die Factory stoppt.

**STOPP beim Übungspatch** · `dotnet run -- TNO` liefert `NEUTRAL`. Laut Spec gilt `KEINE BEWERTUNG`. In `BestimmeSignal` ergibt die leere Liste null Punkte. Damit würde die App fehlende Daten als ausgeglichenes Signal ausgeben.

Die [Korrektur](Program.cs) prüft zuerst die Trefferzahl. Bei bestandenen Prüfungen entscheidet das Team über die Freigabe. Beide Changes liegen im [OpenSpec-Archiv](openspec/changes/archive).

## Woher kommen die Meldungen?

Die App startet einen separaten [MCP-Server](NewsMcp.cs) über stdio. Dessen Tool `fetch_news` liest [fiktive Meldungen](news.json). Die [Hausregeln](Hausregeln.cs) vergeben die Punkte. Bei einem MCP-Fehler bleibt stdout leer.

In Bash zeigt `NEWS_MCP_TRACE=1 dotnet run -- ABL` den Aufruf und die Trefferzahl. In PowerShell setzt ihr vor dem Start `$env:NEWS_MCP_TRACE = "1"`.
