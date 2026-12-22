using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    static Bibliothek bibo;

    private static void Main(string[] args)
    {
        // Kontext und Bibliothek anlegen
        var db = new Db();
        bibo = new Bibliothek(db);

        var beenden = false;

        while(!beenden)
        {
            Console.WriteLine("Möchtest du:");
            Console.WriteLine("    [H]inzufügen");
            Console.WriteLine("    [E]xemplare anzeigen");
            Console.WriteLine("    [A]usleihen");
            Console.WriteLine("    [Z]urückgeben");
            Console.WriteLine("    [B]eenden");

            var wunsch = Console.ReadLine();

            switch (wunsch)
            {
                case "E":
                case "e":
                    ExemplareAnzeigen();
                    break;
                case "A":
                case "a":
                    Ausleihen();
                    break;
                case "Z":
                case "z":
                    Zurückgeben();
                    break;
                case "H":
                case "h":
                    Hinzufügen();
                    break;
                case "B":
                case "b":
                    beenden = true;
                    break;
            }
        }
    }

    private static void Hinzufügen()
    {
        Console.WriteLine("Was willst du hinzufügen?");
        Console.WriteLine("    [A]utor");
        Console.WriteLine("    [B]uch");
        Console.WriteLine("    [M]itglied");

        var wunsch = Console.ReadLine();

        switch (wunsch)
        {
            case "A":
            case "a":
                AutorHinzufügen();
                break;
            case "B":
            case "b":
                BuchHinzufügen();
                break;
            case "M":
            case "m":
                MitgliedHinzufügen();
                break;
        }
    }

    private static void MitgliedHinzufügen()
    {
        Console.WriteLine("Email?");
        var email = Console.ReadLine();

        bibo.MitgliedHinzufügen(email);
    }

    private static void BuchHinzufügen()
    {
        Console.WriteLine("Titel?");

        var titel = Console.ReadLine();

        var buch = new Buch
        {
            Titel = titel,
            Autoren = new List<Autor>(),
            Exemplare = new List<Exemplar>()
        };

        Console.WriteLine("Wie viele Exemplare?");

        var exemplare = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < exemplare; i++)
        {
            buch.Exemplare.Add(new Exemplar());
        }

        bibo.AutorenAnzeigen();
        var autoren = bibo.GetAutoren();

        Console.WriteLine("Welche Autoren (Id) hinzufügen, Enter zum beenden:");

        while(true)
        {
            var eingabe = Console.ReadLine();

            if (eingabe == "")
            {
                break;
            }

            var autorId = Convert.ToInt32(eingabe);
            var autor = autoren.First(autor => autor.Id == autorId);

            buch.Autoren.Add(autor);
        }

        bibo.BuchHinzufügen(buch);
    }

    private static void AutorHinzufügen()
    {
        Console.WriteLine("Name?");
        
        var name = Console.ReadLine();

        Console.WriteLine("Geburtsjahr?");

        var geburtsjahr = Convert.ToInt32(Console.ReadLine());

        bibo.AutorHinzufügen(name, geburtsjahr);
    }

    private static void Zurückgeben()
    {
        Console.WriteLine($"\nWelches Exemplar (Id) soll zurückgegeben werden?");
        var exemplarId = Convert.ToInt32(Console.ReadLine());
        
        if (!bibo.Zurückgeben(exemplarId))
        {
            Console.WriteLine("Zurückgeben fehlgeschlagen");
        }
        else
        {
            Console.WriteLine("Zurückgeben erfolgreich");
        }
    }

    private static void Ausleihen()
    {
        // Welches Mitglied soll ausleihen?
        bibo.MitgliederAnzeigen();
        Console.WriteLine("Welches Mitglied (Id)?");
        var mitgliedId = Convert.ToInt32(Console.ReadLine());
        var mitglied = bibo.MitgliedSuchen(mitgliedId);

        // Welches Exemplar soll ausgeliehen werden?
        Console.WriteLine($"\nWelches Exemplar (Id) soll {mitglied.Email} ausleihen?");
        var exemplarId = Convert.ToInt32(Console.ReadLine());
        var exemplar = bibo.ExemplarSuchen(exemplarId);

        // Ausleihen
        if (bibo.Ausleihen(mitglied, exemplar))
        {
            Console.WriteLine("Exemplar erfolgreich ausgeliehen");
        }
        else
        {
            Console.WriteLine("Fehler: Exemplar ist bereits ausgeliehen.");
        }
    }

    private static void ExemplareAnzeigen()
    {
        bibo.BücherUndExemplareAnzeigen();
    }

    private static void NachAutorSuchen()
    {
        var db = new Db();

        Console.WriteLine("Nach Autor suchen:");
        var suchString = Console.ReadLine();

        var autoren = db.Autoren
            .Select(autor => new
            {
                autor.Name,
                AnzahlBücher = autor.Bücher.Count,
                Bücher = autor.Bücher
                    .Select(buch => new { buch.Titel })
                    .ToList()
            })
            .Where(autor => autor.Name.Contains(suchString))
            .ToList();
        
        foreach (var autor in autoren)
        {
            Console.WriteLine($"{autor.Name} (hat {autor.AnzahlBücher} Bücher geschrieben)");

            foreach (var buch in autor.Bücher)
            {
                Console.WriteLine($"    {buch.Titel}");
            }
        }
        
    }

    private static void BücherUndAutoren()
    {
        var db = new Db();

        // // So geht auch, aber wir holen alles aus der Datenbank, auch
        // // Spalten, die uns gar nicht interessieren
        // var bücher = db.Bücher.Include(buch => buch.Autoren).ToList();

        var bücher = db.Bücher
            .Select(buch => new
            {
                buch.Titel,
                Autoren = buch.Autoren
                    .Select(autor => new { autor.Name })
                    .OrderBy(autor => autor.Name)
                    .ToList()
            })
            .ToList();

        foreach (var buch in bücher)
        {
            Console.WriteLine(buch.Titel);

            foreach (var autor in buch.Autoren)
            {
                Console.WriteLine($"    {autor.Name}");
            }
        }
    }



    // static void ZeigeBücherFürAutorOhneNavProp()
    // {
    //     var db = new Db();

    //     var alleAutoren = db.Autoren
    //         .Select(autor => new { autor.Id, autor.Name })
    //         .OrderBy(autor => autor.Name)
    //         .ToList();

    //     foreach (var autor in alleAutoren)
    //     {
    //         Console.WriteLine($"{autor.Id}: {autor.Name}");
    //     }

    //     Console.WriteLine("Die Bücher welchen Autors möchtest du sehen? (Id eingeben)");

    //     var autorId = Convert.ToInt32(Console.ReadLine());

    //     var bücher = db.Bücher
    //         .Where(buch => buch.AutorId == autorId)
    //         .Select(buch => new { buch.Titel });

    //     foreach (var buch in bücher)
    //     {
    //         Console.WriteLine(buch.Titel);
    //     }
    // }

    static void ZeigeBücherFürAutorMitNavProp()
    {
        var db = new Db();

        var alleAutoren = db.Autoren.Include(autor => autor.Bücher).ToList();

        foreach (var autor in alleAutoren)
        {
            Console.WriteLine($"{autor.Id}: {autor.Name}");
        }

        Console.WriteLine("Die Bücher welchen Autors möchtest du sehen? (Id eingeben)");

        var autorId = Convert.ToInt32(Console.ReadLine());

        var bücher = alleAutoren.First(autor => autor.Id == autorId).Bücher;

        foreach (var buch in bücher)
        {
            Console.WriteLine(buch.Titel);
        }
    }

    // static void ZeigeAlleBücher()
    // {
    //     // Instanz von Db Kontext erzeugen für Datenbankzugriff
    //     // (hier Kurzversion die man so nicht verwenden würde)
    //     var db = new Db();

    //     var alleBücher = db.Bücher.ToList();

    //     foreach (var buch in alleBücher)
    //     {
    //         Console.WriteLine($"Buch: Id = {buch.Id}, Titel = {buch.Titel}, Autor = {buch.Autor}");
    //     }
    // }
}