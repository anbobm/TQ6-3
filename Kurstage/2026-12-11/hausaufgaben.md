# Aufgabe 4

Eine Firma möchte unterschiedliche Arten von Mitarbeitern verwalten.

Erstelle ein Interface:
```csharp
interface IEmployee
{
    double CalculateSalary();
}
```


Erstelle zwei Klassen:

`FullTimeEmployee`

- Name
- Monatsgehalt

`Freelancer`

- Name
- Stundenlohn
- Gearbeitete Stunden

Beide Klassen sollen `IEmployee` implementieren.

`CalculateSalary()` soll jeweils das Monatsgehalt berechnen.

Schreibe anschließend eine Methode:
```csharp
static void PrintSalary(IEmployee employee)
{
    // Name und berechnetes Gehalt ausgeben
}
```

Teste die Methode mit beiden Mitarbeitertypen.

Erstelle eine `List<IEmployee>` und speichere beide Mitarbeitertypen darin. Iteriere über die Liste und gib alle Gehälter aus.

# Aufgabe 5

Ein Dokument kann gedruckt und gespeichert werden. Ein Bild kann ebenfalls gedruckt und gespeichert werden.

Erstelle folgende Interfaces:
```csharp
interface IPrintable
{
    void Print();
}

interface ISaveable
{
    void Save(string path);
}
```


Erstelle drei Klassen:

- `Document`
- `Image`
- `Printer`

Anforderungen:

* `Document`: `IPrintable`, `ISaveable`
* `Image`: `IPrintable`, `ISaveable`
* `Printer`: `IPrintable`

Implementiere alle Methoden (mit simuliertem Verhalten über die Konsolenausgabe).

Schreibe zwei Methoden:
```csharp
static void PrintObject(IPrintable obj)
{
    // ...
}

static void SaveObject(ISaveable obj, string path)
{
    // ...
}
```

Teste, welche Objekte an welche Methoden übergeben werden können.
Warum kann ein Printer nicht an SaveObject() übergeben werden?


# Aufgabe 7


Ein Programm soll Nachrichten über unterschiedliche Kanäle verschicken können.

Erstelle ein Interface:
```csharp
interface IMessageSender
{
    void SendMessage(string recipient, string message);
}
```


Erstelle drei Implementierungen:

- `EmailSender`
- `SmsSender`
- `PushNotificationSender`

Jede Implementierung soll eine passende Konsolenausgabe erzeugen.

Erstelle anschließend eine Klasse `NotificationService`.

Diese Klasse soll:

- Ein `IMessageSender`-Objekt im Konstruktor entgegennehmen.
- Das Objekt in einem privaten Feld speichern.
- Eine Methode `Notify(string recipient, string message)` anbieten.
- Intern die Methode `SendMessage()` aufrufen.

Beispiel für die Verwendung:

```csharp
var emailSender = new EmailSender();
var notificationService = new NotificationService(emailSender);

notificationService.Notify("max@example.com", "Hallo Max!");
```

Teste das Ganze auch mit `SmsSender` und `PushNotificationSender`.

Zusatzfragen:
1. Warum verwendet `NotificationService` den Typ `IMessageSender` statt `EmailSender`?
2. Muss `NotificationService` geändert werden, wenn eine neue Implementierung `WhatsAppSender` hinzukommt?
3. Welchen Vorteil hat diese Konstruktion gegenüber einer direkten Instanziierung von `EmailSender` innerhalb von `NotificationService`?