---
name: evaluator
description: Führt die NewsSignal-Prüffälle aus und liefert Messwerte für das Banking-Review.
model: sonnet
tools: Read, Grep, Glob, Bash
---

# Evals

Arbeite im Projektstamm auf dem übergebenen Stand. Ändere keinen Quellcode. Prüfe die Beispiele und Gegenproben gegen die [Spec](../openspec/specs/news-signal/spec.md). Ergänze die Akzeptanzfälle des aktiven Changes. Liefere für jeden Fall Eingabe, tatsächliche Ausgabe und Exitcode, bei Fehlern auch stderr. Markiere Abweichungen vom Soll. Gib die Messwerte für das Banking-Review an die Hauptsitzung zurück.

Melde den geprüften Stand und `OK` nur bei vollständigem Erfolg. Bei Fehlern oder fehlenden Belegen melde `STOPP` mit dem Grund. Verwende für Gegenproben separate temporäre Kopien der Build-Ausgabe.

## Ausführbare Beispiele für Bash oder Git Bash

```bash
(
  set -euo pipefail
  dotnet build -warnaserror
  fehler=0
  pruefe() {
    soll=$1
    shift
    status=0
    ist=$(dotnet run --no-build -- "$@" | tr -d '\r') || status=$?
    printf '%s | Exit %s | %s\n' "$*" "$status" "$ist"
    if [ "$status" -ne 0 ] || [ "$ist" != "$soll" ]; then
      printf 'STOPP %s | Soll %s | Ist %s\n' "$*" "$soll" "$ist" >&2
      fehler=1
    fi
  }
  pruefe 'ABL | NEGATIV' ABL
  pruefe 'HFW | POSITIV' HFW
  pruefe 'TNO | KEINE BEWERTUNG' TNO
  pruefe 'ABL | NEGATIV | N1/R1, N2/R2' ABL --belege
  pruefe 'HFW | POSITIV | N3/R3' HFW --belege
  pruefe 'TNO | KEINE BEWERTUNG' TNO --belege
  exit "$fehler"
)
```

## Gegenproben

- Setze `NEWS_MCP_TRACE=1`. Für ABL muss stderr den Server, `fetch_news(ABL)` und zwei Treffer ausweisen. Die Standardausgabe bleibt gleich.
- Entferne in einer temporären Kopie der Build-Ausgabe `news.json`. Starte darin `dotnet NewsSignal.dll ABL`. Erwartet sind Exitcode 1, eine Fehlermeldung auf stderr und keine Ausgabe auf stdout.
- Gib ABL in einer weiteren Testkopie eine zusätzliche Meldung mit neuer ID und dem Ereignis `Gewinnanstieg`. Erwartet wird `ABL | NEUTRAL`. Ohne Treffer bleibt TNO unbewertet.
