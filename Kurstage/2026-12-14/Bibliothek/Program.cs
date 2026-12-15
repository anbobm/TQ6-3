internal class Program
{
    private static void Main(string[] args)
    {
        // Instanz von Db Kontext erzeugen für Datenbankzugriff
        // (hier Kurzversion die man so nicht verwenden würde)
        var db = new Db();

        var alleBücher = db.Bücher.ToList();

        foreach (var buch in alleBücher)
        {
            Console.WriteLine($"Buch: Id = {buch.Id}, Titel = {buch.Titel}, Autor = {buch.Autor}");
        }
    }
}