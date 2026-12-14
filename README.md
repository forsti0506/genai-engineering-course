# NewsSignal · Musterlösung

Das [Startprojekt](https://github.com/forsti0506/genai-engineering-course/tree/main) enthält die Übung. Für die Musterlösung braucht ihr das .NET 10 SDK. Beim ersten Build lädt NuGet das MCP-SDK.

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

Die drei [Rollen](agents/) enthalten Modell und Werkzeuge im YAML-Kopf. Mit Claude Code startest du den [Orchestrator](agents/orchestrator.md) im geklonten Projekt so.

```sh
claude --plugin-dir . --agent genai-engineering-course:orchestrator
```

Bei einem anderen Ordnernamen ersetzt du `genai-engineering-course` durch diesen Namen. Für einzelne OpenSpec-Schritte und das Standard-Code-Review gilt die [Modellwahl](AGENTS.md). Unterstützt dein Tool keinen Modellwechsel, nutze getrennte Sitzungen.

| Schritt | Modell | Ergebnis |
| --- | --- | --- |
| Propose | Opus | Vorschlag und prüfbare Fachregeln |
| Apply | Sonnet | C#-Änderung im bestätigten Umfang |
| Code-Review | Opus | Technische Befunde des Standard-Reviewers |
| [Evals](agents/evaluator.md) | Sonnet | Gemessene Ausgaben und Fehlerfälle |
| [Banking-Review](agents/reviewer.md) | Opus | Unabhängiges Urteil aus der Kundenberatung |
| Archive | Sonnet | Aktualisierte Spec nach Freigabe durch das Team |

**Sofort testen** – Die Beleganzeige ist bereits umgesetzt. Starte in einer frischen Sitzung mit diesem Auftrag.

> Lies AGENTS.md. Prüfe die Beleganzeige ohne Codeänderung. Nutze das Standard-Code-Review und die Evals. Übergib die Ausgaben an einen frischen Banking-Subagenten. Zeige mir alle drei Ergebnisse.

**Neues Feature planen** – Für einen weiteren Durchlauf mit OpenSpec 2.4.1 genügt diese Idee.

> Lies AGENTS.md. Plane mit Propose den Change `anzahl-anzeigen`. Mit `--anzahl` möchte ich sehen, wie viele Meldungen dem Signal zugrunde liegen. Warte vor Apply auf meine Bestätigung.

## Warum ein Banking-Subagent?

Beim [Übungspatch](probe/signal.patch) ergibt die Summe einer leeren Liste null. Das kann der Standard-Reviewer im Code erkennen. Die Kundenberaterin erklärt die Folge im Gespräch.

> Bei `TNO | NEUTRAL` würde ich sagen, dass sich die Meldungen ausgleichen. Tatsächlich liegt keine einzige Meldung vor. Deshalb muss die Anzeige `KEINE BEWERTUNG` lauten.

**Gegenprobe** – Gib dem Banking-Subagenten `ABL | NEGATIV | N1/R2, N2/R1`. Das Signal stimmt, aber die vertauschten Regeln führen zu einer falschen Erklärung. Erwartet wird `STOPP`.

Die beiden bisherigen Changes liegen im [OpenSpec-Archiv](openspec/changes/archive).

## Woher kommen die Meldungen?

Die App startet einen separaten [MCP-Server](NewsMcp.cs) über stdio. Dessen Tool `fetch_news` liest [fiktive Meldungen](news.json). Die [Hausregeln](Hausregeln.cs) vergeben die Punkte. Bei einem MCP-Fehler bleibt stdout leer.

In Bash zeigt `NEWS_MCP_TRACE=1 dotnet run -- ABL` den Aufruf und die Trefferzahl. In PowerShell setzt ihr vor dem Start `$env:NEWS_MCP_TRACE = "1"`.
