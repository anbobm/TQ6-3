        Unternehmen unternehmen =
            new Unternehmen("CodeFactory GmbH");

        Entwickler entwickler1 = new Entwickler(
            "Max", "Mustermann", 1001,
            4200, 2020, "C#", 5);

        Entwickler entwickler2 = new Entwickler(
            "Lisa", "Musterfrau", 1002,
            4500, 2019, "Java", 7);

        Manager manager1 = new Manager(
            "Anna", "Schmidt", 2001,
            6000, 2018, 8, "IT");

        Manager manager2 = new Manager(
            "Peter", "Müller", 2002,
            5800, 2021, 5, "Vertrieb");

        Praktikant praktikant1 = new Praktikant(
            "Tom", "Weber", 3001,
            1200, 2026, "IT", 6);

        Praktikant praktikant2 = new Praktikant(
            "Sarah", "Fischer", 3002,
            1100, 2026, "Marketing", 3);

        unternehmen.MitarbeiterHinzufuegen(entwickler1);
        unternehmen.MitarbeiterHinzufuegen(entwickler2);
        unternehmen.MitarbeiterHinzufuegen(manager1);
        unternehmen.MitarbeiterHinzufuegen(manager2);
        unternehmen.MitarbeiterHinzufuegen(praktikant1);
        unternehmen.MitarbeiterHinzufuegen(praktikant2);

        unternehmen.AlleMitarbeiterAnzeigen();

        unternehmen.AlleArbeitenLassen();

        // Mitarbeiter suchen
        Console.WriteLine("\nSuche nach Personalnummer 1002:");

        Mitarbeiter gefunden =
            unternehmen.MitarbeiterSuchen(1002);

        if (gefunden != null)
        {
            gefunden.InfoAusgeben();
        }
        else
        {
            Console.WriteLine("Mitarbeiter nicht gefunden.");
        }

        // Mitarbeiter entfernen
        Console.WriteLine("\nMitarbeiter entfernen:");

        unternehmen.MitarbeiterEntfernen(3002);

        // Gesamte Personalkosten berechnen
        Console.WriteLine("\nGesamte monatliche Personalkosten:");

        double personalkosten =
            unternehmen.GesamtePersonalkostenBerechnen();

        Console.WriteLine($"{personalkosten:C}");

        // Jahresgehalt und Betriebszugehörigkeit anzeigen
        Console.WriteLine("\nJahresgehalt und Betriebszugehörigkeit:");

        int aktuellesJahr = DateTime.Now.Year;

        foreach (int nummer in new[] { 1001, 1002, 2001, 2002, 3001 })
        {
            Mitarbeiter m = unternehmen.MitarbeiterSuchen(nummer);

            if (m != null)
            {
                Console.WriteLine(
                    $"{m.Vorname}: {m.BerechneJahresgehalt():C} Jahresgehalt");

                Console.WriteLine(
                    $"Betriebszugehörigkeit: " +
                    $"{m.BerechneBetriebszugehoerigkeit(aktuellesJahr)} Jahre");
            }
        }

        // Zusatzaufgabe: Mitarbeiter mit höchstem Gehalt
        Console.WriteLine("\nMitarbeiter mit dem höchsten Gehalt:");

        Mitarbeiter bestverdiener =
            unternehmen.MitarbeiterMitHoechstemGehalt();

        if (bestverdiener != null)
        {
            Console.WriteLine(
                $"{bestverdiener.Vorname} {bestverdiener.Nachname} " +
                $"mit {bestverdiener.Gehalt:C} monatlich.");
        }

        // Spezielle Methoden der Unterklassen aufrufen
        Console.WriteLine("\nSpezielle Mitarbeiteraktionen:");

        entwickler1.CodeReviewDurchfuehren();
        manager1.MeetingAbhalten();
        praktikant1.AufgabeLernen();