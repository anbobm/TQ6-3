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

        Console.WriteLine();
    }

    public Mitarbeiter MitarbeiterSuchen(int personalnummer)
    {
        return mitarbeiterListe.FirstOrDefault(
            m => m.Personalnummer == personalnummer);
    }

    public void MitarbeiterEntfernen(int personalnummer)
    {
        Mitarbeiter mitarbeiter = MitarbeiterSuchen(personalnummer);

        if (mitarbeiter != null)
        {
            mitarbeiterListe.Remove(mitarbeiter);
            Console.WriteLine(
                $"{mitarbeiter.Vorname} wurde entfernt.");
        }
        else
        {
            Console.WriteLine("Mitarbeiter wurde nicht gefunden.");
        }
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

        return summe;
    }

    public Mitarbeiter MitarbeiterMitHoechstemGehalt()
    {
        return mitarbeiterListe
            .OrderByDescending(m => m.Gehalt)
            .FirstOrDefault();
    }
}