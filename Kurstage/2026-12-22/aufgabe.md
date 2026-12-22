# Aufgabe

Schreibe eine Konsolenanwendung, mit der der Nutzer seine Impfungen verwalten kann. Der Nutzer kann:

* Impfungen speichern (z.B. so "Grippe, 22.12.2026, Impfstoff Influvac, Charge X02")
* Impfstatus anzeigen lassen (z.B. "Masern: vollständig", "Tetanus: Auffrischung nötig", etc..)

Ziel ist eine Umsetzung als Lehrprojekt. Es sollen nicht tatsächliche Impfschemas implementiert werden, die komplex sein können. Vereinfachungen sind also erwartet.

Beispiel für Datumsvergleiche
```csharp
// DateTime Objekt für den Zeitpunkt 22.12.2016 (0 Uhr)
var impfzeitpunkt = new DateTime(2016, 12, 22);

// aktuellen Zeitpunkt vergleichen mit Impfzeitpunkt + 10 Jahre
var auffrischungNötig = impfzeitpunkt.AddYears(10) < DateTime.Now;
```