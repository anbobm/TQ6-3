# Aufgabe 1

Ergänze das `Bibliothek`-Projekt so, dass der Benutzer den Namen (oder Teil des Namens) eines Autors eingeben kann, und anschließend alle passenden Autoren angezeigt bekommt, und wie viele Bücher diese jeweils verfasst haben.

# Aufgabe 2

Gib zusätzlich zu jedem Treffer die zugeordneten Buchtitel aus. 

# Aufgabe 3

Erweitere das Projekt um eine Entität `Exemplar` mit einem Attribut `AusgeliehenAm`(`DateTime`).

Ein Exemplar ist ein konkretes Buch, das ein Mitglied der Bibliothek ausleihen könnte, unsere `Buch`-Entität entspricht dann dem *Werk*.

Verbinde die beiden Entitäten mit der entsprechenden Relationship.

# Aufgabe 4

Füge dem Projekt die Entität `Mitglied` hinzu. Ein Mitglied soll übere eine Email-Adresse verfügen und Buch-Exemplare ausleihen können.

Ergänze Properties und Datenbank entsprechend.

# Aufgabe 5

Den Ausleihvorgang hatten wir (simuliert) direkt im Hauptprogramm ausgeführt.

Nun haben wir eine Klasse `Bibliothek` hinzugefügt, die dafür folgende Methoden bereitstellt:

* `void BücherUndExemplareAnzeigen()`
* `void MitgliederAnzeigen()`
* `void Ausleihen(Mitglied mitglied, Exemplar exemplar)`
* `Exemplar ExemplarSuchen(int id)`
* `Mitglied MitgliedSuchen(int id)`

Um diese Aufgaben zu erfüllen bekommt die `Bibliothek`-Klasse im Konstruktor ein `Db`-Objekt für den Datenbankzugriff übergeben.

Das Hauptprogramm verwendet dann das Bibliothek-Objekt wie folgt um die Ausleihe zu realisieren:

```csharp
// Kontext und Bibliothek anlegen
var db = new Db();
var bibo = new Bibliothek(db);

// Welches Mitglied soll ausleihen?
bibo.MitgliederAnzeigen();
Console.WriteLine("Welches Mitglied (Id)?");
var mitgliedId = Convert.ToInt32(Console.ReadLine());
var mitglied = bibo.MitgliedSuchen(mitgliedId);

// Welches Exemplar soll ausgeliehen werden?
bibo.BücherUndExemplareAnzeigen();
Console.WriteLine($"\nWelches Exemplar (Id) soll {mitglied.Email} ausleihen?");
var exemplarId = Convert.ToInt32(Console.ReadLine());
var exemplar = bibo.ExemplarSuchen(exemplarId);

// Ausleihen (ohne Prüfung)
bibo.Ausleihen(mitglied, exemplar);
```

Implementiere die Methoden der Klasse `Bibliothek`.