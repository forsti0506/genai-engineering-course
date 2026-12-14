# NewsSignal · Musterlösung

Den Startcode findet ihr auf dem Workshop-Branch. Hier seht ihr, wie ein Coding-Agent den Ablauf in [AGENTS.md](AGENTS.md) steuert. Zum Ausführen der C#-App genügt das .NET 10 SDK. Beim ersten Build lädt NuGet das MCP-SDK.

```sh
git clone -b musterloesung https://github.com/forsti0506/genai-engineering-course.git
cd genai-engineering-course
dotnet run -- ABL
```

## So arbeitet die Factory

| Station | Entscheidung |
| --- | --- |
| [OpenSpec](openspec/specs/news-signal/spec.md) | Welche Ausgabe erwarten wir? |
| [Review](review.md) | Welche Abweichung lässt sich reproduzieren? |
| [Orchestrator](AGENTS.md) | Nachbessern oder nach spätestens drei Runden stoppen? |
| [Evals](evals.md) | Welche Fälle sichern die Änderung ab? |

Die Markdown-Dateien leiten den Coding-Agenten an. Der Mensch gibt die Änderung frei.

## Beispiel für das Review

Der [Übungspatch](probe/signal.patch) gehört zum Startcode. Er liefert für TNO fälschlich `NEUTRAL`, weil auch eine leere Liste die Summe null hat. [BestimmeSignal](Program.cs) prüft zuerst, ob es überhaupt Treffer gibt. Das Ergebnis ist wieder `TNO | KEINE BEWERTUNG`.

## Woher kommen die Meldungen?

Die App startet einen separaten [MCP-Server](NewsMcp.cs) über stdio. Dessen Tool `fetch_news` liest [fiktive Meldungen](news.json). Die [Hausregeln](Hausregeln.cs) vergeben die Punkte. Bei einem MCP-Fehler bleibt stdout leer.

In Bash zeigt `NEWS_MCP_TRACE=1 dotnet run -- ABL` den Aufruf und die Trefferzahl. In PowerShell setzt ihr vor dem Start `$env:NEWS_MCP_TRACE = "1"`.
