# AI Factory mit NewsSignal

NewsSignal ist ein kleines C#-Modul, das fiktive Börsenmeldungen bewertet. Ihr baut die Factory in Markdown und setzt damit am Ende ein neues Feature um.

## Lokal starten

Ihr braucht Git und das .NET 10 SDK. Prüft mit `dotnet --list-sdks`, ob eine Version 10.0 installiert ist. Unter Windows installiert ihr sie mit `winget install Microsoft.DotNet.SDK.10`. Beim ersten Start lädt NuGet das C#-SDK für MCP.

```sh
git clone https://github.com/forsti0506/genai-engineering-course.git
cd genai-engineering-course
dotnet run -- ABL
```

| Kürzel | Fiktive Firma | Erwartete Ausgabe |
| --- | --- | --- |
| ABL | Alpenblick Bank | `ABL \| NEGATIV` |
| HFW | Hafenwerk | `HFW \| POSITIV` |
| RTH | Rheintal Holding | `RTH \| NEUTRAL` |
| TNO | Technova | `TNO \| KEINE BEWERTUNG` |

Probiert auch `dotnet run -- HFW`, `dotnet run -- RTH` und `dotnet run -- TNO`.

### Woher kommen die Meldungen?

Die C#-App startet einen lokalen [MCP-Server](NewsMcp.cs) über stdio. Nur dessen Tool `fetch_news` liest die fiktiven [Meldungen](news.json). Die [Hausregeln](Hausregeln.cs) vergeben die Punkte. Wenn der Abruf scheitert, bricht die App ab.

**Warum MCP?** Der Server trennt den Datenzugriff von der Fachlogik: Kommen die Meldungen später aus einer echten Quelle, ändert sich nur der Server.

Das ist die E-Banking-Architektur von Tag 2: Ein Quarantäne-LLM liest die rohen, nicht vertrauenswürdigen Meldungen und legt daraus strukturierte Einträge an, wie sie in `news.json` stehen. Der E-Banking-Assistant bekommt diese Einträge über MCP, dazu die Kundendaten. Rohe Meldungen sieht er nie. So erreicht kein nicht vertrauenswürdiger Text das LLM, das die Kundendaten kennt. Heute stehen die Einträge noch von Hand in `news.json`, und statt eines Assistants ruft C#-Code das Tool auf. In den [Zusatzaufgaben](zusatzaufgaben.md) baut ihr beide LLMs ein.

Mit `NEWS_MCP_TRACE=1 dotnet run -- ABL` zeigt Bash den tatsächlichen Aufruf und die Trefferzahl. In PowerShell setzt ihr vorher `$env:NEWS_MCP_TRACE = "1"` und startet dann `dotnet run -- ABL`.

## 1 · OpenSpec integrieren

Für die Übungen braucht ihr GitHub Copilot in VS Code und Node.js ab 22.20 (`node --version`). Installiert die OpenSpec-CLI, falls sie fehlt.

```sh
npm install -g @fission-ai/openspec@2.4.1
openspec init
```

Wählt bei `openspec init` GitHub Copilot und ladet VS Code danach neu (*Developer: Reload Window*). Erstellt im Agent-Modus von Copilot den Change `signal-auslagern`, zum Beispiel mit „openspec propose: …“. Die Signalberechnung soll in die Methode `BestimmeSignal`. Lasst den Code noch unverändert.

Haltet die Ausgaben, die gleich bleiben müssen, als Szenarien der neuen Capability `signalbewertung` fest. Bei reinem Refactoring empfiehlt OpenSpec dem Agenten `skip_specs`: Sagt ihm ausdrücklich, dass ihr trotzdem eine Spec wollt. Beim Archivieren wird daraus die erste Spec in `openspec/specs/`, gegen die Reviewer und Tests später prüfen. Schreibt ihr auf Deutsch, behaltet `SHALL` oder `MUST` in Großbuchstaben bei, sonst schlägt die Validierung fehl.

**So ist OpenSpec aufgebaut:**

| Ort | Inhalt |
| --- | --- |
| `openspec/specs/` | wie sich das System heute verhält |
| `openspec/changes/<name>/proposal.md` | warum und was sich ändert |
| `openspec/changes/<name>/specs/` | nur das Delta: Requirements mit Szenarien, WHEN ist die Eingabe, THEN das Soll |
| `openspec/changes/<name>/design.md` | wie es umgesetzt wird |
| `openspec/changes/<name>/tasks.md` | die Schritte für *apply* |

Ein Change läuft durch *propose → apply → archive*. Den Stand zeigen `openspec status --change signal-auslagern`, `openspec show signal-auslagern` und `openspec validate signal-auslagern`. Welche Vorlage und Regeln euer Agent für eine Datei bekommt, zeigt `openspec instructions proposal --change signal-auslagern`.

## 2 · Review einrichten

Normalerweise setzt jetzt ein Agent die Tasks eures Changes um (OpenSpec *apply*). In dieser Übung ersetzt ein fertiger Patch diesen Schritt. So prüfen alle Teams denselben Diff, und ihr könnt eure Reviews vergleichen. Committet zuerst euren Change, damit `git diff` danach nur den Vorschlag zeigt. Spielt den Vorschlag dann einmal ein.

```sh
git apply --check probe/signal.patch
git apply probe/signal.patch
git diff -- Program.cs
```

**Warum ein eigener Reviewer?** Ein Standardreview kann Fehler finden. Mit einer eigenen Rolle legt ihr fest, welche Fachregel bei jeder Änderung geprüft wird und welcher Befund die Freigabe stoppt.

1. Lasst den Diff in einer frischen Sitzung (in Copilot: ein neuer Chat) mit einem allgemeinen Review gegen den OpenSpec-Auftrag prüfen.
2. Schreibt `agents/reviewer.md`. Fordert Fundstelle, Eingabe, Soll, Ist und Auswirkung. Legt fest, wann `STOPP` gilt.
3. Gebt denselben Diff und Auftrag einer zweiten frischen Sitzung mit eurer Rolle. Könnt ihr aus beiden Antworten dieselbe Freigabeentscheidung ableiten?

*Fundstelle* ist Datei und Zeile, *Eingabe* der Aufruf oder Prüfbefehl, mit dem sich der Befund nachstellen lässt. *Soll* ist die Vorgabe aus dem Auftrag, *Ist* das tatsächliche Verhalten, *Auswirkung* die Folge für Nutzer oder Fachlichkeit. `STOPP` heißt: So darf die Änderung nicht übernommen werden.

Bewahrt den Vorschlag für Station 3 auf. Der Ordner `agents/` ist unsere Projektkonvention: Kein Agent liest ihn automatisch. Um Github Copilot diese Anweisungen befolgen zu lassen, verweist darauf, zum Beispiel aus `AGENTS.md`, oder übergebt die Datei ausdrücklich. Legt `AGENTS.md` oder `.github/copilot-instructions.md` erst in Station 3 an. Copilot liest beide in jedem neuen Chat mit, und das allgemeine Review wäre keines mehr.

## 3 · Ablauf steuern

Verweist in `AGENTS.md` auf `agents/orchestrator.md`. Copilot liest `AGENTS.md` im Projektordner automatisch (Einstellung `chat.useAgentsMdFile`, standardmäßig aktiv). Die Hauptsitzung übergibt einem neuen Subagenten ausdrücklich `agents/reviewer.md` und den Auftrag. In Copilot muss dafür das Subagent-Werkzeug (`runSubagent`) im Werkzeug-Menü des Chats aktiv sein. Ein getrennter Chat geht auch. Korrigiert den Vorschlag, prüft erneut und übergebt nach spätestens drei erfolglosen Runden ans Team. Eine Runde heißt: korrigieren und neu prüfen. Committet das Ergebnis nach der Übergabe, denn Station 4 braucht Vorschlag und Korrektur.

## 4 · Tests ergänzen (optional)

Legt in `agents/tester.md` Eingaben und Sollwerte fest. Der Tester führt sie aus und vergleicht zeichengenau, ohne zu urteilen. Lasst Review und Tests parallel auf demselben Stand laufen. Erkennen die Tests den Unterschied zwischen Vorschlag und Korrektur?

`git restore --source=origin/main Program.cs` und `git apply probe/signal.patch` stellen den Vorschlag her, `git restore Program.cs` holt eure Korrektur zurück.

NewsSignal ist deterministisch, deshalb reicht ein exakter Vergleich. Evals mit Dataset, Ground Truth und Trefferquote braucht ihr, sobald ein LLM im Spiel ist: in den [Zusatzaufgaben](zusatzaufgaben.md).

**Zum Abschluss jeder Station** zeigt ihr einem anderen Team ein Ergebnis, holt Feedback ein und bessert nach. Den Feature-Auftrag bekommt ihr um 16.00 Uhr. Für den Nachmittag gibt es zwei optionale [Zusatzaufgaben](zusatzaufgaben.md).

[OpenSpec](https://github.com/Fission-AI/OpenSpec#quick-start) · [AGENTS.md](https://agents.md/) · [Copilot anpassen](https://code.visualstudio.com/docs/copilot/customization/overview) · [Subagents in Copilot](https://code.visualstudio.com/docs/copilot/agents/subagents) · [Codex mit Ollama](https://docs.ollama.com/integrations/codex)
