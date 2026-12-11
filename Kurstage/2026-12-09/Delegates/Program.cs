class Mitarbeiter
{
    public string Name { get; set; }
    public int Alter { get; set; }
    public double Gehalt { get; set; }
}

class Produkt
{
    public string Name { get; set; }
    public double Preis { get; set; }
}


internal class Program
{
    private static void Main(string[] args)
    {
        Aufgabe14();
    }

    private static void Aufgabe14()
    {
        List<Produkt> produkte =
        [
            new Produkt { Name = "Tastatur", Preis = 49.99 },
            new Produkt { Name = "Maus", Preis = 24.99 },
            new Produkt { Name = "Monitor", Preis = 199.99 },
            new Produkt { Name = "Headset", Preis = 59.99 },
            new Produkt { Name = "Mikrofon", Preis = 89.99 }
        ];

        var summe = produkte.Sum(p => p.Preis);

        var durschnitt = produkte.Average(p => p.Preis);

        var min = produkte.Min(p => p.Preis);

        var max = produkte.Max(p => p.Preis);

        var durchschnittÜber10 = produkte.Where(p => p.Preis > 10).Average(p => p.Preis);
    }

    private static void Aufgabe13()
    {
        List<string> produkte =
        [
            "Tastatur",
            "Maus",
            "Monitor",
            "Headset",
            "Mikrofon"
        ];

        var beginntMitM = produkte.FirstOrDefault(p => p.StartsWith('M'));

        var länger7 = produkte.FirstOrDefault(p => p.Length > 7);

        var drucker = produkte.FirstOrDefault(p => p == "Drucker");
    }

    private static void Aufgabe12()
    {
        List<int> temperaturen = [18, 21, 25, 19, 23, 27];

        var ueber25 = temperaturen.Any(t => t > 25);

        var mindestens18 = temperaturen.All(t => t >= 18);

        var unter20 = temperaturen.Any(t => t < 20);

        var kleiner30 = temperaturen.All(t => t < 30);
    }

    private static void Aufgabe11()
    {
        List<Mitarbeiter> mitarbeiter =
        [
            new Mitarbeiter { Name = "Max", Alter = 25, Gehalt = 2800 },
            new Mitarbeiter { Name = "Lisa", Alter = 32, Gehalt = 3500 },
            new Mitarbeiter { Name = "Tom", Alter = 19, Gehalt = 2200 },
            new Mitarbeiter { Name = "Anna", Alter = 45, Gehalt = 4200 },
            new Mitarbeiter { Name = "Peter", Alter = 29, Gehalt = 3100 }
        ];

        var mindestens30 = mitarbeiter.Where(m => m.Alter >= 30);

        var gehaltUeber3000 = mitarbeiter.Where(m => m.Gehalt > 3000);

        var namen = mitarbeiter.Select(m => m.Name);

        var nameUndGehalt = mitarbeiter.Select(m => new {m.Name, m.Gehalt});

        var beginntMitA = mitarbeiter.Where(m => m.Name.StartsWith("A"));
    }

    private static void Aufgabe10()
    {
        List<string> namen =
        [
            "Max",
            "Alexander",
            "Lisa",
            "Christopher",
            "Tom",
            "Anna"
        ];

        var alphabetisch = namen.OrderBy(name => name);

        var nachLänge = namen.OrderBy(name => name.Length);

        var nachLetztemBuchstaben = namen.OrderBy(name => name[name.Length - 1]);

        var nachLängeAbsteigend = namen.OrderByDescending(name => name.Length);

        foreach (var name in nachLängeAbsteigend)
        {
            System.Console.WriteLine(name);
        }
    }

    private static void Aufgabe9()
    {
        List<int> zahlen = [3, 8, 12, 5, 17, 20, 9, 14, 7, 22];

        var verdoppelt = zahlen.Select(x => x * 2);

        var quadriert = zahlen.Select(x => x * x);

        var geminusfünft = zahlen.Select(x => x - 5);

        var alsString = zahlen.Select(x => $"Zahl: {x}");
    }

    private static void Aufgabe8()
    {
        List<int> zahlen = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

        zahlen
            .Where(zahl => zahl % 2 == 0)
            .ToList()
            .ForEach(zahl => Console.WriteLine(zahl));

        zahlen
            .Where(zahl => zahl > 5)
            .ToList()
            .ForEach(zahl => Console.WriteLine(zahl));

        zahlen
            .Where(zahl => zahl % 2 == 0)
            .Select(zahl => zahl * zahl)
            .ToList()
            .ForEach(zahl => Console.WriteLine(zahl));
    }

    private static void Aufgabe7()
    {
        List<int> zahlen = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

        VerarbeiteListe(
            zahlen,
            x => x % 2 == 0,
            x => Console.WriteLine(x)
        );

        VerarbeiteListe(
            zahlen,
            x => x > 5,
            x => Console.WriteLine(x)
        );

        VerarbeiteListe(
            zahlen,
            x => x % 2 == 0,
            x => Console.WriteLine(x*x)
        );
    }

    private static void VerarbeiteListe(
        List<int> zahlen,
        Func<int, bool> func,
        Action<int> action)
    {
        foreach (var zahl in zahlen)
        {
            if (func(zahl))
            {
                action(zahl);
            }
        }
    }

    private static void Aufgabe6()
    {
        var mitarbeiter = new Mitarbeiter
        {
            Name = "Max",
            Gehalt = 3500
        };

        VerarbeiteMitarbeiter(
            mitarbeiter,
            m =>
            {
                Console.WriteLine($"Name: {m.Name}");
                Console.WriteLine($"Gehalt: {m.Gehalt}");
            });
        
        VerarbeiteMitarbeiter(mitarbeiter, m => m.Gehalt += 100);

        VerarbeiteMitarbeiter(
            mitarbeiter,
            m =>
            {
                Console.WriteLine($"Name: {m.Name}");
                Console.WriteLine($"Gehalt: {m.Gehalt}");
            });

        VerarbeiteMitarbeiter(mitarbeiter, m => m.Gehalt = 0);

        VerarbeiteMitarbeiter(
            mitarbeiter,
            m =>
            {
                Console.WriteLine($"Name: {m.Name}");
                Console.WriteLine($"Gehalt: {m.Gehalt}");
            });
    }

    private static void VerarbeiteMitarbeiter(
        Mitarbeiter mitarbeiter,
        Action<Mitarbeiter> action)
    {
        action(mitarbeiter);
    }

    private static void Aufgabe5()
    {
        Console.WriteLine(PruefeZahl(12, x => x % 2 == 0));
        Console.WriteLine(PruefeZahl(12, x => x > 100));
        Console.WriteLine(PruefeZahl(12, x => x % 3 == 0));
    }

    private static bool PruefeZahl(int zahl, Func<int, bool> func)
    {
        return func(zahl);
    }

    private static void Hallo(string name)
    {
        Console.WriteLine($"Hallo {name}!");
    }

    private static void Aufgabe4()
    {
        Begruesse("Max", name => Console.WriteLine($"Hallo {name}"));
        Begruesse("Max", name => Console.WriteLine($"Guten Morgen {name}!"));
        Begruesse("Max", name => Console.WriteLine(name.ToUpper()));
    }

    private static void Begruesse(string name, Action<string> action)
    {
        action(name);
    }

    private static void Aufgabe3()
    {
        int ergebnis = VerarbeiteZahl(15, zahl => zahl * 2);

        Console.WriteLine(ergebnis);
    }

    private static void Aufgabe2()
    {
        int ergebnis = VerarbeiteZahl(15, Verdopple);

        Console.WriteLine(ergebnis);
    }

    private static int VerarbeiteZahl(int zahl, Func<int, int> func)
    {
        return func(zahl);
    }

    private static int Verdopple(int zahl)
    {
        return 2 * zahl;
    }
}