# Aufgabe 1

Erstelle ein Interface `IPrintable`.

Es soll folgende Methode enthalten:
`void Print();`


Erstelle anschließend zwei Klassen:

- `Invoice` (Rechnung)
- `Report` (Bericht)

Beide Klassen sollen `IPrintable` implementieren.

Die Methode `Print()` soll jeweils eine passende Nachricht in der Konsole ausgeben.

Erstelle in `Main()` von beiden Klassen ein Objekt und rufe `Print()` auf.


# Aufgabe 2

Ein Onlineshop soll unterschiedliche Zahlungsmöglichkeiten unterstützen.

Erstelle ein Interface `IPaymentMethod` mit folgender Methode:
`void Pay(double amount);`


Erstelle drei Klassen:
- `CreditCard`
- `PayPal`
- `BankTransfer`
Alle drei Klassen implementieren `IPaymentMethod`.

Die Methode `Pay()` soll jeweils eine unterschiedliche Ausgabe erzeugen, beispielsweise:
```
Bezahle 49,99 Euro mit Kreditkarte.
```

Erstelle anschließend folgende Methode:
```csharp
static void ProcessPayment(IPaymentMethod paymentMethod, double amount)
{
    // ...
}
```

Die Methode soll die Zahlung über das übergebene Interface ausführen.

Teste sie mit allen drei Zahlungsarten.

Zusatzfrage: Warum muss `ProcessPayment()` nicht wissen, ob es sich um PayPal oder eine Kreditkarte handelt?

# Aufgabe 3

Erstelle zwei Interfaces:
- `ISwimmable` mit einer Methode `Swim` ohne Parameter und Rückgabewert
- `IFlyable` mit einer Methode `Fly` ohne Parameter und Rückgabewert


Erstelle folgende Klassen:
- `Duck`
- `Fish`
- `Eagle`

Implementiere die Interfaces passend.

Implementiere die jeweiligen Methoden mit passenden Konsolenausgaben.

Erstelle anschließend Objekte aller drei Klassen und teste ihre Fähigkeiten.

Zusatzaufgabe: Schreibe eine Methode `MakeItFly(IFlyable animal)`, die jedes Objekt zum Fliegen bringt, das `IFlyable` implementiert.