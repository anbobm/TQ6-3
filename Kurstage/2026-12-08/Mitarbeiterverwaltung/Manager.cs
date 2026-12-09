public class Manager : Mitarbeiter
{
    public int AnzahlMitarbeiter { get; set; }
    public string Abteilung { get; set; }

    public Manager(
        string vorname,
        string nachname,
        int personalnummer,
        double gehalt,
        int einstellungsjahr,
        int anzahlMitarbeiter,
        string abteilung)
        : base(vorname, nachname, personalnummer, gehalt, einstellungsjahr)
    {
        AnzahlMitarbeiter = anzahlMitarbeiter;
        Abteilung = abteilung;
    }

    public override void Arbeiten()
    {
        Console.WriteLine(
            $"{Vorname} leitet die Abteilung {Abteilung}.");
    }

    public void MeetingAbhalten()
    {
        Console.WriteLine($"{Vorname} hält ein Meeting ab.");
    }

    public override void InfoAusgeben()
    {
        base.InfoAusgeben();
        Console.WriteLine($"Abteilung: {Abteilung}");
        Console.WriteLine($"Anzahl Mitarbeiter: {AnzahlMitarbeiter}");
    }
}