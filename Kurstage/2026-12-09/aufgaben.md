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

# Aufgabe 7

Schreibe eine Methode `VerarbeiteListe`, die:
- eine Liste von Ganzzahlen entgegennimmt,
- einen `Func<int, bool>` entgegennimmt, der entscheidet, welche Zahlen berücksichtigt werden,
- einen `Action<int>` entgegennimmt, die mit jeder passenden Zahl ausgeführt wird.
Die Methode soll alle Zahlen durchlaufen:
1. Prüfe jede Zahl mit der übergebenen Func.
2. Wenn das Ergebnis true ist, führe die Action aus.
Beispielaufruf:
```csharp
List<int> zahlen = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

VerarbeiteListe(
    zahlen,
    x => x % 2 == 0,
    x => Console.WriteLine(x)
);
```


Ausgabe:
```
2
4
6
8
10
```

Zusatzaufgaben:
- Gib nur Zahlen aus, die größer als 5 sind.
- Gib nur Zahlen aus, die durch 3 teilbar sind.
- Gib die Quadrate aller geraden Zahlen aus.

# Aufgabe 8

Erreiche das Gleiche wie in Aufgabe 7, allerdings ohne Methode `VerarbeiteListe()`, dafür mit der Nacheinanderausführung zweier Linq-Extensions.


# Aufgabe 9

Gegeben ist die Liste:
```csharp
List<int> zahlen = [3, 8, 12, 5, 17, 20, 9, 14, 7, 22];
```

Verwende `Select`, um:
1. Eine neue Sequenz zu erzeugen, in der jede Zahl verdoppelt wurde.
2. Jede Zahl zu quadrieren.
3. Von jeder Zahl 5 abzuziehen.
4. Jede Zahl in einen String umzuwandeln, der beispielsweise "Zahl: 8" enthält.
Hinweis: `Select` erwartet eine Funktion, die einen Wert entgegennimmt und einen neuen Wert zurückgibt.

# Aufgabe 10

Gegeben ist folgende Liste:

```csharp
List<string> namen =
[
    "Max",
    "Alexander",
    "Lisa",
    "Christopher",
    "Tom",
    "Anna"
];
```

Verwende `OrderBy`, um:
1. Die Namen alphabetisch zu sortieren.
2. Die Namen nach ihrer Länge zu sortieren.
3. Die Namen nach ihrem letzten Buchstaben zu sortieren.
Zusatz: Verwende `OrderByDescending`, um die Namen nach Länge absteigend zu sortieren.

# Aufgabe 11

Gegeben ist folgende Klasse:
```csharp
class Mitarbeiter
{
    public string Name { get; set; }
    public int Alter { get; set; }
    public double Gehalt { get; set; }
}
```


Und folgende Liste:
```csharp
List<Mitarbeiter> mitarbeiter =
[
    new Mitarbeiter { Name = "Max", Alter = 25, Gehalt = 2800 },
    new Mitarbeiter { Name = "Lisa", Alter = 32, Gehalt = 3500 },
    new Mitarbeiter { Name = "Tom", Alter = 19, Gehalt = 2200 },
    new Mitarbeiter { Name = "Anna", Alter = 45, Gehalt = 4200 },
    new Mitarbeiter { Name = "Peter", Alter = 29, Gehalt = 3100 }
];
```

Bearbeite folgende Aufgaben:
1. Finde alle Mitarbeiter, die mindestens 30 Jahre alt sind.
2. Finde alle Mitarbeiter, die mehr als 3000 € verdienen.
3. Erzeuge eine Liste, die nur die Namen aller Mitarbeiter enthält.
4. Erzeuge eine Liste mit den Namen und Gehältern aller Mitarbeiter. Verwende dafür anonyme Objekte:
```csharp
new { m.Name, m.Gehalt }
```
5. Finde alle Mitarbeiter, deren Name mit A beginnt.