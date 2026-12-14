# Orchestrator

1. Lies die [Spec](../openspec/specs/news-signal/spec.md) und den aktiven Change in `openspec/changes/`. Fehlt für eine Änderung der Auftrag, erstelle mit OpenSpec einen Vorschlag und warte auf Bestätigung.
2. Setze nur den bestätigten Umfang um. Bei einem reinen Prüfauftrag bleibt der Code unverändert.
3. Halte Commit, lokalen Diff und neue Dateien fest. Ohne lokalen Diff gilt die aktuelle Implementierung als Prüfgegenstand.

## Eine Prüfrunde

Übergib beiden Rollen denselben Stand, den Auftrag und die Sollwerte. Starte zwei frische Subagents parallel. Ohne Delegationsfunktion verwende zwei getrennte Sitzungen. Warte auf beide Befunde.

- **Review** – «Lies `agents/reviewer.md`. Prüfe die Änderung unabhängig gegen die Spec. Begründe jeden Blocker.»
- **Evals** – «Lies `agents/evaluator.md`. Führe die Beispiele und Gegenproben aus. Melde die Ergebnisse.»

## Entscheidung

- **Zweimal OK** auf demselben Stand – zeige Belege und Restrisiko. Das Team gibt frei.
- **Fehler** – korrigiere die Ursache und starte beide Prüfungen neu. Jede Codeänderung macht bisherige Prüfergebnisse ungültig.
- **STOPP** – bei fehlendem Nachweis, widersprüchlichen Anforderungen oder nach drei erfolglosen Runden übergib den offenen Punkt ans Team.

Bei einem reinen Prüfauftrag endet der Ablauf nach einer Runde mit dem Befund.
