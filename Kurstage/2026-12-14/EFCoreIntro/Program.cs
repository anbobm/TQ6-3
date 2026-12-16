using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static void Main(string[] args)
    {
        ManyToManyRelationshipBeispiel();
    }

    private static void ManyToManyRelationshipBeispiel()
    {
        var db = new Db();

        var users = db.Users
            .Select(user => new
            {
                user.Name,
                Gruppen = user.Gruppen.Select(gruppe => new { gruppe.Name })
            });
        
        foreach (var user in users)
        {
            Console.WriteLine(user.Name);

            foreach (var gruppe in user.Gruppen)
            {
                Console.WriteLine($"    {gruppe.Name}");
            }
        }
    }

    static void IncludeBeispiel1()
    {
        var db = new Db();

        // Für Navigation Properties ist ein Include nötig,
        // da im Hintergrund ein Join zu einer anderen Tabelle
        // ausgeführt werden muss
        var users = db.Users.Include(user => user.Gruppen).ToList();

        // var user1 = users.First();
        // Console.WriteLine($"{user1.Id} {user1.Name} {user1.Gruppe.Name}");
    }

    static void IncludeBeispiel2()
    {
        var db = new Db();

        // Auch für Navigation Properties, die Collections von Entitäten
        // in einer one to many relationship sind muss man explizit ein
        // Include machen
        var gruppe1 = db.Gruppen.Include(gruppe => gruppe.Users).First();
        var userVonGruppe1 = gruppe1.Users;

        foreach (var user in userVonGruppe1)
        {
            Console.WriteLine(user.Name);
        }
    }

    static void EFCoreBeispiel1()
    {
        // Instanz von Db Kontext erzeugen für Datenbankzugriff
        // (hier Kurzversion die man so nicht verwenden würde)
        var db = new Db();

        // alle Nutzer
        var allUsers = db.Users.ToList();

        // alle Nutzer wo der Name "i" enthält
        var nutzerMitI = db.Users.Where(user => user.Name.Contains("i")).ToList();

        // neuen Nutzer anlegen
        var user = new User()
        {
            Name = "Petra Toll",
            Email = "petra.toll@example.org"
        };
        db.Users.Add(user);
        db.SaveChanges(); // bei Änderungen nicht vergessen

        // Daten ändern
        var user1 = db.Users.FirstOrDefault(user => user.Id == 5);
        user1.Email = "tom@tomswebseite.com";
        db.SaveChanges();

        // Nutzer löschen
        db.Users.Remove(user1);
        db.SaveChanges();
        
    }
}