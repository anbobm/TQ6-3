# Aufgabe 1

Erstelle ein neues Konsolenprojekt mit dem Namen `Bibliothek`.
Installiere das Paket `Microsoft.EntityFrameworkCore.Sqlite` in diesem Projekt.
Erstelle eine Klasse `Db`, die von `DbContext` erbt und folgende Methode überschreibt:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder.UseSqlite("Data Source=database.db");
```

Erstelle eine Klasse `Buch` mit folgenden Properties:

* Id (int)
* Titel (string)
* Autor (string)

Füge deiner Kontext-Klasse `Db` eine Property für eine Tabelle Bücher hinzu:

```csharp
public DbSet<Buch> Bücher { get; set; }
```

Im Hauptprogramm kannst du jetzt darauf zugreifen:

```csharp
// Instanz von Db Kontext erzeugen für Datenbankzugriff
// (hier Kurzversion die man so nicht verwenden würde)
var db = new Db();

var alleBücher = db.Bücher.ToList();
```

Warum kommt ein Laufzeitfehler?

# Aufgabe 2

Bearbeite die `database.db`, z.B. mit dem SQLite Browser, so dass sie eine entsprechende Tabelle Bücher enthält und füge ein paar Testdaten hinzu.

Gib anschließend in deinem Hauptprogramm alle Bücher der Tabelle in einem formatierten String aus, z.B.

```text
Buch: Id = 1, Titel = Das Parfüm, Autor = Patrick Süskind
etc...
```