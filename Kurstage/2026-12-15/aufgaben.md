# Aufgabe 1

Im Projekt `Bibliothek` war der `Autor` in der `Buch`-Klasse ein einfacher String.

Ändere den Code so, dass der Autor anstatt eines Strings eine eigene Entität mit einem Namen (string) und einem Geburtsjahr (int) ist.

Zwischen Buch und Autor soll eine 1:n-Beziehung bestehen: jedes Buch hat einen Autor und ein Autor kann mehrere Bücher verfasst haben.

Die Klassen Buch und Autor sollen entsprechend *navigation properties* bekommen:

* Buch.Autor vom Typ Buch
* Autor.Bücher vom Typ List\<Buch\>

Vergiss nicht, die Datenbank auf das neue Modell anzupassen: füge Autoren hinzu und referenziere ihren Foreign Key in den Buch-Einträgen.

Schreibe anschließend das Hauptprogramm so, dass nach dem Start alle Autorennamen zusammen mit ihrer Id ausgegeben werden.
Dann soll der Benutzer eine Autor-Id eingeben können und es werden alle zu diesem Autor gehörigen Bücher ausgegeben.

Tu dies in zwei Varianten: einmal unter Nutzung der Navigation Properties, und einmal ohne.

# Aufgabe 2

Stelle sicher, dass der Benutzer die Autoren alphabetisch sortiert angezeigt bekommt. Lade außerdem nur benötigte Inhalte aus der Datenbank, nicht alle Spalten.

(Hint: [Aufgabe 11 (4)](https://github.com/anbobm/TQ6-3/blob/main/Kurstage/2026-12-09/aufgaben.md#aufgabe-11))