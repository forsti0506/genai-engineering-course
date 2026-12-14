# Design

## Decisions

Der MCP-Client ruft `fetch_news` auf. Nur bei Erfolg erhält `BestimmeSignal` die Treffer. Die Methode kennt weder MCP noch die Konsole.

## Risks / Trade-offs

Auch eine leere Liste summiert sich zu null. Prüft zuerst, ob Meldungen vorliegen. Nur bei vorhandenen Meldungen darf die Summe null zu `NEUTRAL` führen.
