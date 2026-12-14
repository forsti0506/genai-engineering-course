# AI Factory mit NewsSignal

NewsSignal ist ein kleines C#-Modul, das fiktive Börsenmeldungen bewertet. Ihr baut die Factory in Markdown und setzt damit am Ende ein neues Feature um.

## Lokal starten

Ihr braucht Git und das .NET 10 SDK. Beim ersten Start lädt NuGet das C#-SDK für MCP.

```sh
git clone -b mcp-start https://github.com/forsti0506/genai-engineering-course.git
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

Spielt den Änderungsvorschlag einmal ein.

```sh
git apply --check probe/signal.patch
git apply probe/signal.patch
git diff -- Program.cs
```

Legt `.github/agents/reviewer.agent.md` mit YAML-Kopf an. Gebt der Rolle einen Namen, eine Beschreibung und Leserechte. Darunter beschreibt ihr in Markdown, wie sie den Vorschlag gegen den Auftrag prüft. Verlangt für jede Abweichung einen Beleg. Die Korrektur folgt in Station 3.

## 3 · Ablauf steuern

Verweist in `AGENTS.md` auf `.github/agents/orchestrator.agent.md`. Die Hauptsitzung steuert Korrektur und erneutes Review. Probiert den Ablauf am Vorschlag aus. Nach spätestens drei erfolglosen Runden übernimmt das Team.

## 4 · Evals ergänzen (optional)

Legt `.github/agents/evaluator.agent.md` mit Eingaben und Sollwerten an. Lasst den Orchestrator Review und Evals parallel auf demselben Stand starten. Erkennt der Evaluator den Unterschied zwischen Vorschlag und Korrektur?

**Profile laden** – startet nach Änderungen eine neue Sitzung. [Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/create-custom-agents-for-cli) erkennt die Markdown-Profile direkt. Für [Codex](https://developers.openai.com/codex/subagents/) legt ihr pro Subagent eine TOML-Datei in `.codex/agents/` an. Verweist in `developer_instructions` auf das jeweilige Markdown-Profil.

**Zum Abschluss jeder Station** zeigt ihr einem anderen Team ein Ergebnis, holt Feedback ein und bessert nach. Den Feature-Auftrag bekommt ihr um 16.00 Uhr.

[OpenSpec](https://github.com/Fission-AI/OpenSpec#quick-start) · [AGENTS.md](https://agents.md/) · [Codex mit Ollama](https://docs.ollama.com/integrations/codex)
