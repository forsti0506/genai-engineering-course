# Proposal

## Why

Vor dem Umbau brauchen wir einen Massstab für das Review. Welche Ausgaben müssen gleich bleiben?

## What Changes

Wir erfassen das bisherige Verhalten in OpenSpec und verschieben die Berechnung in `BestimmeSignal`.

## Capabilities

### New Capabilities

- `news-signal` dokumentiert erstmals, wie NewsSignal fiktive Meldungen abruft und bewertet.

## Impact

Die Änderung betrifft die Berechnung in C#. Der Aufruf und das MCP-Tool bleiben gleich.
