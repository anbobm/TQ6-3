using System.Collections.Frozen;

class Mitarbeiter
{
    public string Name { get; set; }
    public double Gehalt { get; set; }
}

internal class Program
{
    private static void Main(string[] args)
    {
        Aufgabe8();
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