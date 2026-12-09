# Aufgabe 1

Schreibe eine Methode `VerarbeiteZahl`, die:
- eine Ganzzahl entgegennimmt,
- einen `Func<int, int>` als Parameter entgegennimmt,
- die Funktion auf die übergebene Zahl anwendet,
- das Ergebnis zurückgibt.

# Aufgabe 2

Rufe die Methode `VerarbeiteZahl` auf. Das Argument für den Parameter des Typs `Func<int, int>` soll eine Methode `Verdopple` sein, die du selbst schreiben musst und die eine übergebene Ganzzahl verdoppelt und zurückgibt.

# Aufgabe 3

Rufe die Methode `VerarbeiteZahl` auf wie in Aufgabe 2, aber verwende statt der Methode `Verdopple` eine lambda-Expression die dasselbe tut.

# Aufgabe 4

Schreibe eine Methode `Begruesse`, die:

- einen Namen als String entgegennimmt,
- eine `Action<string>` als Parameter entgegennimmt,
- die Action mit dem Namen aufruft.

Rufe die Methode mit verschiedenen Actions auf:

- Eine Action, die den Namen mit "Hallo" begrüßt.
- Eine Action, die den Namen mit "Guten Morgen" begrüßt.
- Eine Action, die den Namen in Großbuchstaben ausgibt.

Beispielausgabe:

```text
Hallo Max!
Guten Morgen Max!
MAX
```

# Aufgabe 5

Schreibe eine Methode `PruefeZahl`, die:
- eine Ganzzahl entgegennimmt,
- einen `Func<int, bool>` als Parameter entgegennimmt,
- das Ergebnis der Funktion zurückgibt.
Teste die Methode mit verschiedenen Bedingungen:
- Ist die Zahl gerade?
- Ist die Zahl größer als 100?
- Ist die Zahl durch 3 teilbar?

Frage: Welchen generischen delegate-Typ kann ich anstatt `Func<int, bool>` auch verwenden?

# Aufgabe 6

Gegeben ist folgende Klasse:
```csharp
class Mitarbeiter
{
    public string Name { get; set; }
    public double Gehalt { get; set; }
}
```

Schreibe eine Methode VerarbeiteMitarbeiter, die:
- einen Mitarbeiter entgegennimmt,
- eine `Action<Mitarbeiter>` entgegennimmt,
- diese Action auf den Mitarbeiter anwendet.
Teste die Methode mit folgenden Actions:
1. Gibt den Namen und das Gehalt aus.
2. Erhöht das Gehalt um 100 €.
3. Setzt das Gehalt auf 0 €.