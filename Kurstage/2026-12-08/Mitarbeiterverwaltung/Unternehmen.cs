public class Unternehmen
{
    public string Firmenname { get; set; }

    private List<Mitarbeiter> mitarbeiterListe;

    public Unternehmen(string firmenname)
    {
        Firmenname = firmenname;
        mitarbeiterListe = new List<Mitarbeiter>();
    }

    public void MitarbeiterHinzufuegen(Mitarbeiter mitarbeiter)
    {
        mitarbeiterListe.Add(mitarbeiter);
        Console.WriteLine(
            $"{mitarbeiter.Vorname} wurde hinzugefügt.");
    }

    public void AlleMitarbeiterAnzeigen()
    {
        Console.WriteLine($"Mitarbeiter von {Firmenname}:");


        foreach (Mitarbeiter mitarbeiter in mitarbeiterListe)
        {
            mitarbeiter.InfoAusgeben();
        }

        // // Alternative
        // mitarbeiterListe.ForEach(mitarbeiter => mitarbeiter.InfoAusgeben());

        Console.WriteLine();
    }

    public Mitarbeiter MitarbeiterSuchen(int personalnummer)
    {
        foreach (var mitarbeiter in mitarbeiterListe)
        {
            if (mitarbeiter.Personalnummer == personalnummer)
            {
                return mitarbeiter;
            }
        }

        return null;

        // // Alternative
        // return mitarbeiterListe
        //     .FirstOrDefault(m => m.Personalnummer == personalnummer);
    }

    public void MitarbeiterEntfernen(int personalnummer)
    {
        Mitarbeiter mitarbeiter = MitarbeiterSuchen(personalnummer);

        if (mitarbeiter == null)
        {
            Console.WriteLine("Mitarbeiter wurde nicht gefunden.");
            return;
        }

        mitarbeiterListe.Remove(mitarbeiter);
        Console.WriteLine(
            $"{mitarbeiter.Vorname} wurde entfernt.");
    }

    public void AlleArbeitenLassen()
    {
        Console.WriteLine("Alle Mitarbeiter arbeiten:");

        foreach (Mitarbeiter mitarbeiter in mitarbeiterListe)
        {
            mitarbeiter.Arbeiten();
        }
    }

    public double GesamtePersonalkostenBerechnen()
    {
        double summe = 0;

        foreach (Mitarbeiter mitarbeiter in mitarbeiterListe)
        {
            summe += mitarbeiter.Gehalt;
        }

        // // Alternative
        // summe = mitarbeiterListe.Sum(m => m.Gehalt);

        return summe;
    }

    public Mitarbeiter MitarbeiterMitHoechstemGehalt()
    {
        return mitarbeiterListe
            .OrderByDescending(m => m.Gehalt)
            .FirstOrDefault();
    }
}