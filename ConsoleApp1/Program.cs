namespace ConsoleApp1;

class Program
{
    private static void Main(string[] args)
    {
    }

    public static void PolymorphieBeispiel()
    {
        Tier tier1 = new Katze("Felix");
        Tier tier2 = new Hund("Bello", "Schäferhund");
        // Tier tier3 = new Tier("Foo");

        MachTierGeräusch(tier1);
        MachTierGeräusch(tier2);
        // MachTierGeräusch(tier3);
    }

    public static void MachTierGeräusch(Tier tier)
    {
        tier.LautGeben();
    }

    public static void AufgabeKonstruktoren()
    {
        var buch1 = new Buch("Das Parfüm");
        var buch2 = new Buch("Das Parfüm", "Patrick Süskind");

        Console.WriteLine(buch1.Autor);
        Console.WriteLine(buch2.Autor);
    }

    public static void AufgabeDictionaries3()
    {
        List<string> woerter = ["Apfel", "Banane", "Apfel", "Orange", "Banane", "Apfel"];

        Dictionary<string, int> ergebnis = ZaehleWorte(woerter);

        foreach (var eintrag in ergebnis)
        {
            Console.WriteLine($"{eintrag.Key}: {eintrag.Value}");
        }
        // Ausgabe:
        // Apfel: 3
        // Banane: 2
        // Orange: 1
    }
    
    public static Dictionary<string, int> ZaehleWorte(List<string> woerter)
    {
        var result = new Dictionary<string, int>();

        foreach (var wort in woerter)
        {
            if (result.ContainsKey(wort))
            {
                result[wort] += 1;
            }
            else
            {
                result[wort] = 1;
            }

            // Alternative
            // result[wort] = result.GetValueOrDefault(wort, 0) + 1;
        }

        return result;
    }

    public static void AufgabeDictionaries1()
    {
                var telefonbuch = new Dictionary<string, string>
        {
            { "Alice", "555-598123"},
            { "Bob",   "555-934242"}
        };
        
        Console.WriteLine(SucheTelefonnummer(telefonbuch, "Bob"));
        //Ausgabe: 555-934242

        Console.WriteLine(SucheTelefonnummer(telefonbuch, "Malory"));
        //Ausgabe: Nicht gefunden
    }

    public static string SucheTelefonnummer(Dictionary<string, string> telefonbuch,
        string name)
    {
        if (telefonbuch.ContainsKey(name))
        {
            return telefonbuch[name];
        }
        
        return "Nicht gefunden";

        // Alternative
        // return telefonbuch.GetValueOrDefault(name, "Nicht gefunden");
    }

    public static (string Name, string Telefonnummer) SucheTelefonnummer2(Dictionary<string, string> telefonbuch,
        string name)
    {
        if (telefonbuch.ContainsKey(name))
        {
            return (Name: name, Telefonnummer: telefonbuch[name]);
        }
        
        return (Name: name, Telefonnummer: "Nicht gefunden");

        // Alternative
        // return telefonbuch.GetValueOrDefault(name, "Nicht gefunden");
    }

    static void AufgabeArrayMitZufallszahlen()
    {
        int[] zufallszahlen = new int[30];
        var random = new Random();
        
        for (int i = 0; i < zufallszahlen.Length; i++)
        {
            zufallszahlen[i] = random.Next(1, 101);
        }

        Console.WriteLine(string.Join(", ", zufallszahlen));
    }

    static void AufgabeArrayForSchleife()
    {
        string[] array = ["null", "eins", "zwo", "drei", "vier", "fünf", "sechs"];

        for(int i = 0; i <= 6; i++)
        {
            Console.WriteLine(array[i]);
        }

        // Alternative mit foreach
        foreach (var element in array)
        {
            Console.WriteLine(element);
        }
    }

    static void AufgabeVielfacheVonDrei()
    {
        int sum = 0;
        for(int i = 0; i <= 100; i += 3)
        {
            sum += i;
        }

        Console.WriteLine(sum);
    }

    static void AufgabeForSchleife()
    {
        Console.WriteLine("Bis wohin soll aufsummiert werden?");
        var ziel = Convert.ToInt32(Console.ReadLine());

        int sum = 0;
        for(int i = 0; i <= ziel; i++)
        {
            sum += i;
        }

        Console.WriteLine($"Summe = {sum}");
    }

    static void ArrayResize()
    {
        int[] zahlen = [1, 2, 3];

        Array.Resize(ref zahlen, 4);

        foreach (var zahl in zahlen)
        {
            Console.Write($"{zahl}, ");
        }
    }

    static void ForSchleife()
    {
        for (int i = 0; i < 3; i++)
        {
            Console.Write(i);
        }

        // Äquivalent als while-Schleife:
        int n = 0;
        while (n < 3)
        {
            Console.Write(n);
            n++;
        }
    }

    static void WhileSchleife()
    {
        // (1 + 2 + ... + 10) * 2 = ...

        int i = 2;
        int sum = 1;
        string ausgabe = "(1";

        while (i <= 10)
        {
            sum += i;
            ausgabe += $" + {i}";
            i++;
        }

        ausgabe += $") * 2 = {sum * 2}";
        Console.WriteLine(ausgabe);
    }

    static string NotenSwitchExpression(int punkte)
    {
        return punkte switch
        {
            < 0 or > 100 => "ungültig",
            >= 92 => "sehr gut",
            >= 81 => "gut",
            >= 67 => "befriedigend",
            >= 50 => "ausreichend",
            >= 30 => "mangelhaft",
            _ => "ungenügend"
        };
    }

    static void NotenSwitch()
    {
        Console.WriteLine("Punkte?");
        var punkte = Convert.ToInt32(Console.ReadLine());

        switch (punkte)
        {
            case < 0:
            case > 100:
                Console.WriteLine("ungültige Punktzahl");
                break;
            case >= 92:
                Console.WriteLine("sehr gut");
                break;
            case >= 81:
                Console.WriteLine("gut");
                break;
            case >= 67:
                Console.WriteLine("befriedigend");
                break;
            case >= 50:
                Console.WriteLine("ausreichend");
                break;
            case >= 30:
                Console.WriteLine("mangelhaft");
                break;
            default:
                Console.WriteLine("ungenügend");
                break;
        }
    }

    static void NotenIfElse()
    {
        Console.WriteLine("Punkte?");
        var punkte = Convert.ToInt32(Console.ReadLine());

        if (punkte < 0 || punkte > 100)
        {
            Console.WriteLine("ungültige Punktzahl");
        }
        else if (punkte >= 92)
        {
            Console.WriteLine("sehr gut");
        }
        else if (punkte >= 81)
        {
            Console.WriteLine("gut");
        }
        else if (punkte >= 67)
        {
            Console.WriteLine("befriedigend");
        }
        else if (punkte >= 50)
        {
            Console.WriteLine("ausreichend");
        }
        else if (punkte >= 30)
        {
            Console.WriteLine("mangelhaft");
        }
        else
        {
            Console.WriteLine("ungenügend");
        }
    }

    static void Zufallszahl()
    {
        var random = new Random();
        Console.WriteLine(random.Next(5, 15));
    }

    static void Aufgabe1()
    {
        int a = 7;
        int b = 3;
        Console.WriteLine($"Addition: {a} + {b} = {a + b}");
    }

    static void Aufgabe2()
    {
        Console.Write("Kantenlänge a? ");
        var a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Kantenlänge b? ");
        var b = Convert.ToDouble(Console.ReadLine());

        var c = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));
        Console.WriteLine($"Hypotenuse: {c}");
    }
}