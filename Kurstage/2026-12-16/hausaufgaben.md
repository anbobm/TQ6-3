# Aufgabe 1

Ergänze das Projekt `Bibliothek` wie folgt:

Die Relationship zwischen Autor und Buch war bisher als 1:n-Relationship konzipiert. Um das Datenmodell realistischer zu machen, überführen wir diese in eine m:n-Relationship.

* Autor behält `List<Buch> Bücher`
* Buch erhält `List<Autor> Autoren` (statt `Autor Autor`)

Passe Code und Datenbank entsprechend an.

Das Programm soll beim Start dann alle Buchtitel zusammen mit dem/den Autor/en ausgeben, z.B.:

```
Das Parfüm
    Patrick Süskind
Der Prozess
    Franz Kafka
Die Verwandlung
    Franz Kafka
The C Programming Language
    Brian W. Kernighan
    Dennis M. Ritchie
Design Patterns: Elements of Reusable Object-Oriented Software
    Erich Gamma
    Richard Helm
    Ralph Johnson
    John Vlissides
```

*Zusatz:* Hole dabei nur die Spalten aus der Datenbank, die tatsächlich benötigt werden. Die Autoren sollen alphabetisch sortiert angezeigt werden.