using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static void Main(string[] args)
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