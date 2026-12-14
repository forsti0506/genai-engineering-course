# Design

## Decisions

Signal und Belege verwenden dieselben Treffer. Die Ausgabe verbindet Quelle und Regel mit `/` und trennt mehrere Paare durch Komma und Leerzeichen. Ein zweiter Abruf entfällt.

## Risks / Trade-offs

Ohne Treffer oder ohne Option entfällt das gesamte Zusatzfeld einschliesslich Trennzeichen. So bleibt die Standardausgabe stabil.
