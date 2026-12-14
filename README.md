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

**Copilot CLI** – öffnet im Projekt eine neue Sitzung und wählt mit `/agent` den `orchestrator`. **Codex** – startet im Projekt eine neue Sitzung. [AGENTS.md](AGENTS.md) weist der Hauptsitzung die Orchestrierung zu. Die [zwei Codex-Profile](.codex/agents/) verweisen auf dieselben Markdown-Anweisungen.

> Prüfe die Beleganzeige gegen die aktuelle OpenSpec-Spezifikation. Starte dafür reviewer und evaluator parallel, warte auf beide und zeige mir die Befunde. Ändere keinen Code.

| Rolle | Aufgabe |
| --- | --- |
| [orchestrator](.github/agents/orchestrator.agent.md) | Liest den [Auftrag](openspec/specs/news-signal/spec.md), delegiert und stoppt nach höchstens drei Prüfrunden. |
| [reviewer](.github/agents/reviewer.agent.md) | Vergleicht Code und Auftrag unabhängig und dokumentiert Abweichungen. |
| [evaluator](.github/agents/evaluator.agent.md) | Führt die sechs Beispiele und Gegenproben aus. |

Das Team gibt die Änderung frei. Die abgeschlossenen Changes liegen im [OpenSpec-Archiv](openspec/changes/archive).

## Beispiel für das Review

Der [Übungspatch](probe/signal.patch) gehört zum Startcode. Er liefert für TNO fälschlich `NEUTRAL`, weil auch eine leere Liste die Summe null hat. [BestimmeSignal](Program.cs) prüft zuerst, ob es überhaupt Treffer gibt. Das Ergebnis ist wieder `TNO | KEINE BEWERTUNG`.

## Woher kommen die Meldungen?

Die App startet einen separaten [MCP-Server](NewsMcp.cs) über stdio. Dessen Tool `fetch_news` liest [fiktive Meldungen](news.json). Die [Hausregeln](Hausregeln.cs) vergeben die Punkte. Bei einem MCP-Fehler bleibt stdout leer.

In Bash zeigt `NEWS_MCP_TRACE=1 dotnet run -- ABL` den Aufruf und die Trefferzahl. In PowerShell setzt ihr vor dem Start `$env:NEWS_MCP_TRACE = "1"`.
