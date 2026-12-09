public class Praktikant : Mitarbeiter
{
    public string Abteilung { get; set; }
    public int PraktikumsdauerInMonaten { get; set; }

    public Praktikant(
        string vorname,
        string nachname,
        int personalnummer,
        double gehalt,
        int einstellungsjahr,
        string abteilung,
        int praktikumsdauerInMonaten)
        : base(vorname, nachname, personalnummer, gehalt, einstellungsjahr)
    {
        Abteilung = abteilung;
        PraktikumsdauerInMonaten = praktikumsdauerInMonaten;
    }

    public override void Arbeiten()
    {
        Console.WriteLine(
            $"{Vorname} unterstützt die Abteilung {Abteilung}.");
    }

    public void AufgabeLernen()
    {
        Console.WriteLine($"{Vorname} lernt eine neue Aufgabe.");
    }

    public override void InfoAusgeben()
    {
        base.InfoAusgeben();
        Console.WriteLine($"Abteilung: {Abteilung}");
        Console.WriteLine(
            $"Praktikumsdauer: {PraktikumsdauerInMonaten} Monate");
    }
}