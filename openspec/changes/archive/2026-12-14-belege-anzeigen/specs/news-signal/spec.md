# Spec Delta

## ADDED Requirements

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
