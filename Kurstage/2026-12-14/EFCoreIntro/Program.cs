internal class Program
{
    private static void Main(string[] args)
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