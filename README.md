# AI Factory mit NewsSignal

NewsSignal ist ein kleines C#-Modul, das fiktive Börsenmeldungen bewertet. Ihr baut die Factory in Markdown und setzt damit am Ende ein neues Feature um.

## Lokal starten

Pro Team braucht ihr eine lokale Kopie, Git und das .NET 10 SDK.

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

Probiert auch `dotnet run -- HFW` und `dotnet run -- TNO`. Die Meldungen und Punktwerte stehen in [Program.cs](Program.cs).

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

Schreibt `review.md`. Lasst den Agenten den Vorschlag in einer neuen Sitzung am Auftrag prüfen. Verlangt für jede Abweichung einen Beleg. Die Korrektur folgt in Station 3.

## 3 · Ablauf steuern

Legt in `AGENTS.md` fest, wann der Agent korrigiert, erneut prüft oder an euch übergibt. Probiert den Ablauf am Vorschlag aus. Nach spätestens drei erfolglosen Runden übernimmt das Team.

## 4 · Evals ergänzen (optional)

Haltet in `evals.md` Eingaben und Sollwerte fest. Prüft, ob die Fälle den ursprünglichen Vorschlag und die Korrektur unterscheiden.

**Zum Abschluss jeder Station** zeigt ihr einem anderen Team ein Ergebnis, holt Feedback ein und bessert nach. Den Feature-Auftrag bekommt ihr um 16.00 Uhr.

[OpenSpec](https://github.com/Fission-AI/OpenSpec#quick-start) · [AGENTS.md](https://agents.md/) · [Codex mit Ollama](https://docs.ollama.com/integrations/codex)
