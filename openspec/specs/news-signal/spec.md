# news-signal Specification

## Purpose

NewsSignal bewertet fiktive Meldungen zu einem Aktienkürzel. Es unterscheidet eine leere Trefferliste von einem technischen Fehler.

## Requirements

### Requirement: Meldungen über MCP abrufen

[MUST] NewsSignal ruft für das angegebene Kürzel das lokale MCP-Tool `fetch_news` über stdio auf.

#### Scenario: Der Abruf scheitert
- **WHEN** der MCP-Server die Meldungen nicht liefern kann
- **THEN** beendet sich NewsSignal mit einem Fehlercode ungleich null und gibt kein Signal aus

### Requirement: Signal berechnen

[MUST] Bei mindestens einem Treffer bestimmt die Punktesumme das Signal. Eine negative Summe ergibt `NEGATIV`, eine positive `POSITIV` und null `NEUTRAL`. Ohne Treffer entfällt die Bewertung.

#### Scenario: Negative Punktesumme
- **WHEN** `dotnet run -- ABL` zwei Meldungen mit +1 und −2 Punkten erhält
- **THEN** lautet die Ausgabe `ABL | NEGATIV`

#### Scenario: Positive Punktesumme
- **WHEN** `dotnet run -- HFW` eine Meldung mit +1 Punkt erhält
- **THEN** lautet die Ausgabe `HFW | POSITIV`

#### Scenario: Erfolgreicher Abruf ohne Treffer
- **WHEN** `dotnet run -- TNO` eine leere Liste erhält
- **THEN** lautet die Ausgabe `TNO | KEINE BEWERTUNG`

### Requirement: Belege auf Wunsch anzeigen

[MUST] Mit `--belege` nach dem Kürzel hängt NewsSignal pro Treffer Quelle und Regel in der Reihenfolge des Abrufs an. Ohne Option oder ohne Treffer bleibt die Ausgabe unverändert.

#### Scenario: Zwei Belege
- **WHEN** das Team `dotnet run -- ABL --belege` ausführt
- **THEN** lautet die Ausgabe `ABL | NEGATIV | N1/R1, N2/R2`

#### Scenario: Ein Beleg
- **WHEN** das Team `dotnet run -- HFW --belege` ausführt
- **THEN** lautet die Ausgabe `HFW | POSITIV | N3/R3`

#### Scenario: Kein Beleg
- **WHEN** das Team `dotnet run -- TNO --belege` ausführt
- **THEN** lautet die Ausgabe `TNO | KEINE BEWERTUNG`
