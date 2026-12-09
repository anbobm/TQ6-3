public abstract class Mitarbeiter
{
    public string Vorname { get; set; }
    public string Nachname { get; set; }
    public int Personalnummer { get; set; }
    public double Gehalt { get; set; }
    public int Einstellungsjahr { get; set; }

    public Mitarbeiter(
        string vorname,
        string nachname,
        int personalnummer,
        double gehalt,
        int einstellungsjahr)
    {
        Vorname = vorname;
        Nachname = nachname;
        Personalnummer = personalnummer;
        Gehalt = gehalt;
        Einstellungsjahr = einstellungsjahr;
    }

    public abstract void Arbeiten();

    public double BerechneJahresgehalt()
    {
        return Gehalt * 12;
    }

    public int BerechneBetriebszugehoerigkeit(int aktuellesJahr)
    {
        return aktuellesJahr - Einstellungsjahr;
    }

    public virtual void InfoAusgeben()
    {
        Console.WriteLine($"Name: {Vorname} {Nachname}");
        Console.WriteLine($"Personalnummer: {Personalnummer}");
        Console.WriteLine($"Monatsgehalt: {Gehalt:C}");
        Console.WriteLine($"Jahresgehalt: {BerechneJahresgehalt():C}");
        Console.WriteLine($"Einstellungsjahr: {Einstellungsjahr}");
    }
}