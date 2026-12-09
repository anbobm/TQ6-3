public class Entwickler : Mitarbeiter
{
    public string Programmiersprache { get; set; }
    public int ErfahrungInJahren { get; set; }

    public Entwickler(
        string vorname,
        string nachname,
        int personalnummer,
        double gehalt,
        int einstellungsjahr,
        string programmiersprache,
        int erfahrungInJahren)
        : base(vorname, nachname, personalnummer, gehalt, einstellungsjahr)
    {
        Programmiersprache = programmiersprache;
        ErfahrungInJahren = erfahrungInJahren;
    }

    public override void Arbeiten()
    {
        Console.WriteLine(
            $"{Vorname} entwickelt Software mit {Programmiersprache}.");
    }

    public void CodeReviewDurchfuehren()
    {
        Console.WriteLine($"{Vorname} führt ein Code-Review durch.");
    }

    public override void InfoAusgeben()
    {
        base.InfoAusgeben();
        Console.WriteLine($"Programmiersprache: {Programmiersprache}");
        Console.WriteLine($"Berufserfahrung: {ErfahrungInJahren} Jahre");
    }
}