# C# Übungsaufgabe: Mitarbeiterverwaltung

## Szenario

Du sollst ein kleines Verwaltungssystem für ein Unternehmen
programmieren. Das Unternehmen beschäftigt verschiedene Arten von
Mitarbeitern. Jeder Mitarbeiter besitzt allgemeine Informationen,
allerdings unterscheiden sich die Mitarbeiter durch ihre Aufgaben und
zusätzlichen Eigenschaften.

Dein Ziel ist es, ein Programm zu entwickeln, mit dem Mitarbeiter
erstellt, verwaltet und deren Gehälter berechnet werden können.

## Teil 1: Basisklasse `Mitarbeiter`

Erstelle eine Klasse `Mitarbeiter` mit folgenden Eigenschaften:

```text
  Eigenschaft        Datentyp
  ------------------ ----------
  Vorname            string
  Nachname           string
  Personalnummer     int
  Gehalt             double
  Einstellungsjahr   int
```

**Konstruktor:**

Erstelle einen Konstruktor, der alle Eigenschaften initialisiert.

**Methoden:**

1.  `Arbeiten()`
    -   Gibt aus, dass der Mitarbeiter gerade arbeitet.
2.  `BerechneJahresgehalt()`
    -   Berechnet das Jahresgehalt anhand des monatlichen Gehalts.
    -   Rückgabewert: `double`
3.  `InfoAusgeben()`
    -   Gibt alle Informationen des Mitarbeiters übersichtlich auf der
        Konsole aus.
4.  `BerechneBetriebszugehoerigkeit(int aktuellesJahr)`
    -   Berechnet, wie viele Jahre der Mitarbeiter bereits im
        Unternehmen beschäftigt ist.
    -   Gibt die Anzahl der Jahre zurück.

## Teil 2: Abgeleitete Klassen

Erstelle drei Klassen, die von `Mitarbeiter` erben.

### Klasse `Entwickler`

Zusätzliche Eigenschaften: - `Programmiersprache` (string) -
`ErfahrungInJahren` (int)

Zusätzliche Anforderungen: - Überschreibe die Methode `Arbeiten()`. -
Die Ausgabe soll beispielsweise lauten: „Max entwickelt gerade eine
Anwendung in C#." - Implementiere eine Methode
`CodeReviewDurchfuehren()`, die eine entsprechende Nachricht ausgibt.

### Klasse `Manager`

Zusätzliche Eigenschaften:

- `AnzahlMitarbeiter` (int)
- `Abteilung` (string)

Zusätzliche Anforderungen:

- Überschreibe die Methode `Arbeiten()`.
- Die Ausgabe soll beispielsweise lauten: "Anna koordiniert gerade ihr
Team."
- Implementiere eine Methode `MeetingAbhalten()`, die eine
entsprechende Nachricht ausgibt.

### Klasse `Praktikant`

Zusätzliche Eigenschaften:

- `Abteilung` (string)
- `PraktikumsdauerInMonaten` (int)

Zusätzliche Anforderungen:

- Überschreibe die Methode `Arbeiten()`.
- Die Ausgabe soll beispielsweise lauten: "Tom lernt gerade neue Aufgaben
in der IT-Abteilung."
- Implementiere eine Methode `AufgabeLernen()`,
die eine entsprechende Nachricht ausgibt.

## Teil 3: Mitarbeiterverwaltung

Erstelle eine Klasse `Unternehmen`.

Diese Klasse soll folgende Eigenschaften besitzen:

-   `Firmenname` (string)
-   Eine Liste `List<Mitarbeiter>` für alle Mitarbeiter.

Implementiere folgende Methoden:
```text
  --------------------------------------------------------------------------------
  Methode                                      Beschreibung
  -------------------------------------------- -----------------------------------
  `MitarbeiterHinzufuegen()`                   Fügt einen neuen Mitarbeiter hinzu.

  `AlleMitarbeiterAnzeigen()`                  Gibt alle Mitarbeiter mit ihren
                                               Informationen aus.

  `MitarbeiterSuchen(int personalnummer)`      Sucht einen Mitarbeiter anhand
                                               seiner Personalnummer.

  `MitarbeiterEntfernen(int personalnummer)`   Entfernt einen Mitarbeiter anhand
                                               seiner Personalnummer.

  `AlleArbeitenLassen()`                       Ruft für alle Mitarbeiter die
                                               Methode `Arbeiten()` auf.

  `GesamtePersonalkostenBerechnen()`           Berechnet die Summe aller
                                               monatlichen Gehälter.
  --------------------------------------------------------------------------------
```

Achte darauf, dass du für die Mitarbeiterliste den Datentyp
`List<Mitarbeiter>` verwendest.

## Teil 4: Hauptprogramm

Erstelle in deiner `Main`-Methode ein kleines Testszenario.

Folgende Anforderungen sollen erfüllt werden:

1.  Erstelle ein Unternehmen mit einem Firmennamen.
2.  Erstelle mindestens:
    -   Zwei Entwickler
    -   Zwei Manager
    -   Zwei Praktikanten
3.  Füge alle Mitarbeiter dem Unternehmen hinzu.
4.  Gib alle Mitarbeiterinformationen aus.
5.  Lass alle Mitarbeiter arbeiten.
6.  Suche einen Mitarbeiter anhand seiner Personalnummer.
7.  Entferne einen Mitarbeiter.
8.  Berechne die gesamten monatlichen Personalkosten.
9.  Gib für jeden Mitarbeiter das Jahresgehalt und die
    Betriebszugehörigkeit aus.

------------------------------------------------------------------------

# Zusatzaufgaben

Die folgenden Erweiterungen sind freiwillig und bauen auf der
Grundaufgabe auf.

## Zusatz 2: Abstrakte Klasse `Mitarbeiter`

Jetzt soll die bisherige Basisklasse `Mitarbeiter` in eine **abstrakte
Klasse** umgewandelt werden.

Ändere die Klasse so, dass:

1.  `Mitarbeiter` als `abstract` deklariert wird.
2.  Die Methode `Arbeiten()` ebenfalls abstrakt wird.
3.  Jede abgeleitete Klasse ihre eigene Implementierung von `Arbeiten()`
    bereitstellen muss.
4.  Die allgemeinen Eigenschaften und Methoden weiterhin in der
    Basisklasse bleiben.

**Zusätzliche Überlegung:**

-   Warum kann man von einer abstrakten Klasse kein direktes Objekt
    erstellen?
-   Warum ist es sinnvoll, dass `Arbeiten()` abstrakt ist?
-   Kann man trotzdem eine `List<Mitarbeiter>` erstellen und darin
    Entwickler, Manager und Praktikanten speichern?

## Zusatz 3: Mitarbeiter mit höchstem Gehalt

Erweitere die Klasse `Unternehmen` um eine Methode:

`Mitarbeiter MitarbeiterMitHoechstemGehalt()`

Die Methode soll den Mitarbeiter mit dem höchsten monatlichen Gehalt
zurückgeben.

Gib anschließend dessen Namen und Gehalt aus.

------------------------------------------------------------------------

## Erwartete Klassenstruktur

So könnte dein fertiges Programm aufgebaut sein:

``` text
                    Mitarbeiter
             (bei Zusatz 2 abstrakt)
                         |
          +--------------+--------------+
          |              |              |
      Entwickler       Manager      Praktikant
          |              |              |
   Programmiersprache  Abteilung     Abteilung
   Erfahrung           Anzahl       Praktikumsdauer
                       Mitarbeiter

                    Unternehmen
                         |
                List<Mitarbeiter>
                         |
          Hinzufügen - Suchen - Entfernen
             Ausgeben - Gehälter berechnen
```