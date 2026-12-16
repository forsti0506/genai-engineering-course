# AI Factory mit NewsSignal

NewsSignal ist ein kleines C#-Modul, das fiktive Börsenmeldungen bewertet. Ihr baut die AI-Factory in Markdown und setzt damit am Ende neue Features um.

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

Das ist die E-Banking-Architektur von Tag 2: [news_raw.json](news_raw.json) veranschaulicht rohe, nicht vertrauenswürdige Meldungen mit Titel und Text. In der echten Architektur liest ein Quarantäne-LLM solche Meldungen und legt daraus strukturierte Einträge an, wie sie in [news.json](news.json) stehen: ID, Ticker und erkanntes Ereignis. Der E-Banking-Assistant bekommt nur diese geprüften Einträge über MCP, zusammen mit den Kundendaten; rohe Meldungen sieht er nie. In dieser Demo wird `news_raw.json` nicht verwendet: Die Einträge in `news.json` sind von Hand vorbereitet, und statt eines Assistants ruft C#-Code das Tool auf. In den [Zusatzaufgaben](zusatzaufgaben.md) baut ihr beide LLMs ein.

Mit `NEWS_MCP_TRACE=1 dotnet run -- ABL` zeigt Bash den tatsächlichen Aufruf und die Trefferzahl. In PowerShell setzt ihr vorher `$env:NEWS_MCP_TRACE = "1"` und startet dann `dotnet run -- ABL`.

## 1 · OpenSpec integrieren

Für die Übungen braucht ihr einen Coding Agent, z.B. GitHub Copilot in VS Code und Node.js ab 22.20 (`node --version`). Installiert die OpenSpec-CLI, falls sie fehlt.

```sh
npm install -g @fission-ai/openspec@2.4.1
openspec init
```

Wählt bei `openspec init` GitHub Copilot und ladet VS Code danach neu (*Developer: Reload Window*).

### Der OpenSpec-Ablauf

Ein Change läuft durch drei Schritte:

1. **propose** beschreibt, warum und was geändert werden soll. Daraus entstehen `proposal.md`, eine Delta-Spec mit den Anforderungen und Szenarien sowie Tasks für die Umsetzung. Ein `design.md` kommt hinzu, wenn die Änderung technische Entwurfsentscheidungen braucht.
2. **apply** setzt die Tasks um. Der Agent ändert den Code oder die Daten und prüft das Ergebnis gegen die Spec.
3. **archive** schließt einen geprüften Change ab. Dabei wird die Delta-Spec in `openspec/specs/` übernommen und der Change archiviert. Archiviert erst, wenn Umsetzung und Prüfung erfolgreich sind.

Die Dateien helfen dabei, Absicht, Sollverhalten und Umsetzung auseinanderzuhalten:

**So ist OpenSpec aufgebaut:**

| Ort | Inhalt |
| --- | --- |
| `openspec/specs/` | wie sich das System heute verhält |
| `openspec/changes/<name>/proposal.md` | warum und was sich ändert |
| `openspec/changes/<name>/specs/` | nur das Delta: Requirements mit Szenarien, WHEN ist die Eingabe, THEN das Soll |
| `openspec/changes/<name>/design.md` | wie es umgesetzt wird |
| `openspec/changes/<name>/tasks.md` | die Schritte für *apply* |

Den Stand eines Changes zeigen `openspec status --change <name>`, `openspec show <name>` und `openspec validate <name>`. Welche Vorlage und Regeln euer Agent für eine Datei bekommt, zeigt `openspec instructions proposal --change <name>`.

### Erster Durchlauf: eine Meldung ergänzen

Übt den ganzen Lebenszyklus an einer kleinen Datenänderung. Die neue fiktive Firma Kronstein (`KST`) bekommt in `news.json` eine Meldung mit dem Ereignis `MehrAufträge`. Bestehende Ausgaben sollen gleich bleiben; zusätzlich soll `dotnet run -- KST` `KST | POSITIV` ausgeben.

**Beispielformulierung für Copilot Chat im Agent-Modus:**

> openspec propose: Erstelle einen Change namens `kst-meldung`. Ergänze bei der Umsetzung in `news.json` eine fiktive Meldung mit einer neuen ID, dem Kürzel `KST` und dem Ereignis `MehrAufträge`. Danach soll `dotnet run -- KST` genau `KST | POSITIV` ausgeben. Erstelle eine Spec für die neue Capability `signalbewertung`. Halte darin die bisherigen Ergebnisse als Szenarien fest: ABL → NEGATIV, HFW → POSITIV, RTH → NEUTRAL und TNO → KEINE BEWERTUNG. Ergänze auch KST → POSITIV. Die bisherigen Ausgaben müssen unverändert bleiben. Erstelle zunächst nur die OpenSpec-Artefakte und ändere noch keine Anwendungsdateien. Schreibe die Spec auf Deutsch und verwende `MUST` oder `SHALL` in Großbuchstaben.

Lasst den Agenten den Change anschließend mit *apply* umsetzen. Prüft danach alle fünf Aufrufe und vergleicht die Ausgabe exakt:

```sh
dotnet run -- ABL
dotnet run -- HFW
dotnet run -- RTH
dotnet run -- TNO
dotnet run -- KST
```

Wenn alle Ergebnisse stimmen, archiviert den Change, zum Beispiel mit „Archiviere kst-meldung und übernimm das Delta in die Hauptspecs.“. Die Spec `signalbewertung` ist dann die gemeinsame Sollvorgabe für die nächste Übung.

## 2 · Feature signal-auslagern

Nutzt die archivierte Spec `signalbewertung` als Maßstab. Erstellt einen Change, der die Signalberechnung aus `Program.cs` in `BestimmeSignal` auslagert. Das Verhalten bleibt unverändert. Da es ein reines Refactoring ist, soll der Change keine neue Spec erzeugen: Setzt `skip_specs: true`. Lasst den Anwendungscode noch unverändert; die Umsetzung wird im nächsten Abschnitt durch einen festen Patch ersetzt.

> openspec propose: Erstelle den Change `signal-auslagern`. Lagere die bestehende Signalberechnung in `Program.cs` in eine Methode namens `BestimmeSignal` aus. Das Verhalten soll sich nicht ändern. Erstelle nur die OpenSpec-Artefakte und ändere keinen Anwendungscode.

## 3 · Review einrichten

Den normalen *apply*-Schritt habt ihr gerade geübt. Für diesen Review ersetzt ein fertiger Patch die erneute Umsetzung durch den Agenten: So prüfen alle Teams denselben Diff und können ihre Reviews vergleichen. Committet zuerst den abgeschlossenen `kst-meldung`-Change samt archivierter Spec und den Auftrag `signal-auslagern`. Spielt danach den Patch ein und prüft den Diff.

```sh
git apply --check probe/signal.patch
git apply probe/signal.patch
git diff -- Program.cs
```

**Warum ein eigener Reviewer?** Ein Standardreview kann Fehler finden. Mit einer eigenen Rolle legt ihr fest, welche Fachregel bei jeder Änderung geprüft wird und welcher Befund die Freigabe stoppt.

1. Lasst den Diff in einer frischen Sitzung (in Copilot: ein neuer Chat) mit einem allgemeinen Review gegen den OpenSpec-Auftrag prüfen.
2. Schreibt `agents/reviewer.md`. Fordert Fundstelle, Eingabe, Soll, Ist und Auswirkung. Legt fest, wann `STOPP` und wann `FREIGABE` gilt.
3. Gebt denselben Diff und Auftrag einer zweiten frischen Sitzung und hängt dort zusätzlich eure Rolle `agents/reviewer.md` an. Könnt ihr aus beiden Antworten dieselbe Freigabeentscheidung ableiten?

*Fundstelle* ist Datei und Zeile, *Eingabe* der Aufruf oder Prüfbefehl, mit dem sich der Befund nachstellen lässt. *Soll* ist die Vorgabe aus dem Auftrag, *Ist* das tatsächliche Verhalten, *Auswirkung* die Folge für Nutzer oder Fachlichkeit. `STOPP` heißt: So darf die Änderung nicht übernommen werden.

Bewahrt den Vorschlag für Station 4 auf. Der Ordner `agents/` ist unsere Projektkonvention: Kein Agent liest ihn automatisch. Um Github Copilot diese Anweisungen befolgen zu lassen, verweist darauf, zum Beispiel aus `AGENTS.md`, oder übergebt die Datei ausdrücklich. Legt `AGENTS.md` oder `.github/copilot-instructions.md` erst in Station 4 an. Copilot liest beide in jedem neuen Chat mit, und das allgemeine Review wäre keines mehr.

## 4 · Ablauf steuern

Verweist in `AGENTS.md` auf `agents/orchestrator.md`. Copilot liest `AGENTS.md` im Projektordner automatisch (Einstellung `chat.useAgentsMdFile`, standardmäßig aktiv). Die Hauptsitzung übergibt einem neuen Subagenten ausdrücklich `agents/reviewer.md` und den Auftrag. In Copilot muss dafür das Subagent-Werkzeug (`runSubagent`) im Werkzeug-Menü des Chats aktiv sein. Ein getrennter Chat geht auch. Korrigiert den Vorschlag, prüft erneut und übergebt nach spätestens drei erfolglosen Runden ans Team. Eine Runde heißt: korrigieren und neu prüfen. 

Committet eure korrigierte `Program.cs`, sobald der Reviewer `FREIGABE` gibt oder das Team nach der Übergabe entschieden hat. Station 5 vergleicht den ursprünglichen Vorschlag aus `probe/signal.patch` mit eurer Korrektur.

## 5 · Tests ergänzen

Schreibt `agents/tester.md`. Die Rolle hat zwei Teile:

1. **Tests schreiben und anpassen:** Legt fest, wie der Tester aus dem Auftrag Tests ableitet. Z.B. Jedes Szenario der Spec ergibt mindestens einen xUnit-Test unter `tests/`: WHEN ist die Eingabe, THEN der Sollwert. Definiert wann und wer tests anpassen darf.
2. **Tests ausführen und Feedback geben:** Definiert wie er tests ausführen und sein Feedback strukturieren soll.



Das Testprojekt legt ihr einmalig mit `dotnet new xunit -n NewsSignal.Tests -o tests` an. Das Beispiel `UnitTest1.cs` könnt ihr löschen.

Der Sollwert kommt immer aus der Spec, nie aus dem Code oder seiner aktuellen Ausgabe. `signal-auslagern` hat keine Delta-Spec, weil das Verhalten gleich bleibt. Die Tests leitet ihr hier deshalb aus `openspec/specs/signalbewertung/spec.md` ab.

Lasst zuerst Teil 1 laufen, danach Teil 2 und das Review parallel auf demselben Stand. Erkennen die Tests den Unterschied zwischen Vorschlag und Korrektur?

`git restore --source=origin/main Program.cs` und `git apply probe/signal.patch` stellen den Vorschlag her, `git restore Program.cs` holt eure Korrektur zurück.

NewsSignal ist deterministisch, deshalb reicht ein exakter Vergleich. Evals mit Dataset, Ground Truth und Trefferquote braucht ihr, sobald ein LLM im Spiel ist: in den [Zusatzaufgaben](zusatzaufgaben.md).

**Zum Abschluss jeder Station** zeigt ihr einem anderen Team ein Ergebnis, holt Feedback ein und bessert nach. Den Feature-Auftrag bekommt ihr um 16.00 Uhr. Für den Nachmittag gibt es drei optionale [Zusatzaufgaben](zusatzaufgaben.md).

[OpenSpec](https://github.com/Fission-AI/OpenSpec#quick-start) · [AGENTS.md](https://agents.md/) · [Copilot anpassen](https://code.visualstudio.com/docs/copilot/customization/overview) · [Subagents in Copilot](https://code.visualstudio.com/docs/copilot/agents/subagents) · [Codex mit Ollama](https://docs.ollama.com/integrations/codex)
