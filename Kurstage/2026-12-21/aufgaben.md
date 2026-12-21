# Aufgabe 1

Modifiziere die `Ausleihen()`-Methode so, dass sie nur erfolgreich Exemplare für das Mitglied ausleiht, wenn das Exemplar nicht bereits ausgeliehen ist. Ändere den Rückgabewert entsprechend. Schreibe dafür eine Methode `IstAusgeliehen(Exemplar exemplar)`, die `true` zurückgibt wenn das Exemplar ausgeliehen ist, ansonsten `false`.

# Aufgabe 2

Ändere das Hauptprogramm so, dass der Benutzer folgende Abfrage erhält:

```
Möchtest du:
    [E]xemplare anzeigen
    [A]usleihen
    [Z]urückgeben
    [B]eenden
```

und dann bei entsprechender Eingabe die genannten Aktionen durchgeführt werden. (Dazu musst du auch `Bibliothek.Zurückgeben(..)` implementieren.)

# Aufgabe 3

Erweitere das Menü so, dass der Benutzer neue Datensätze für die Entitäten anlegen kann (Bücher, Autoren, Exemplare, Mitglieder).