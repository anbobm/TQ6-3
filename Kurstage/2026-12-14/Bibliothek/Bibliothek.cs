using Microsoft.EntityFrameworkCore;

class Bibliothek
{
    Db db;

    public Bibliothek(Db db)
    {
        this.db = db;
    }

    public void AutorHinzufügen(string name, int geburtsjahr)
    {
        var autor = new Autor
        {
            Name = name,
            Geburtsjahr = geburtsjahr
        };

        db.Autoren.Add(autor);
        db.SaveChanges();
    }

    public bool Ausleihen(Mitglied mitglied, Exemplar exemplar)
    {
        if (IstAusgeliehen(exemplar.Id))
        {
            return false;
        }

        exemplar.AusgeliehenVon = mitglied;
        exemplar.AusgeliehenAm = DateTime.Now;

        db.SaveChanges();

        return true;
    }

    public bool Zurückgeben(int id)
    {
        if (!IstAusgeliehen(id))
        {
            return false;
        }

        var exemplar = ExemplarSuchen(id);

        exemplar.AusgeliehenVon = null;
        exemplar.AusgeliehenAm = null;

        db.SaveChanges();

        return true;
    }

    public bool IstAusgeliehen(int id)
    {
        return db.Exemplare
            .Where(exemplar => exemplar.Id == id)
            .Select(exemplar => exemplar.AusgeliehenVon != null)
            .First();
    }

    public Exemplar ExemplarSuchen(int id)
    {
        return db.Exemplare.First(exemplar => exemplar.Id == id);
    }

    public Mitglied MitgliedSuchen(int id)
    {
        return db.Mitglieder.First(mitglied => mitglied.Id == id);
    }

    public void MitgliederAnzeigen()
    {
        foreach (var mitglied in db.Mitglieder)
        {
            Console.WriteLine($"{mitglied.Id}: {mitglied.Email}");
        }
    }

    public void BücherUndExemplareAnzeigen()
    {
        var bücher = db.Bücher
            .Include(buch => buch.Exemplare)
                .ThenInclude(exemplar => exemplar.AusgeliehenVon)
            .ToList();
        
        foreach (var buch in bücher)
        {
            Console.WriteLine($"{buch.Titel}");

            foreach (var exemplar in buch.Exemplare)
            {
                Console.WriteLine($"    {exemplar.Id}: {(exemplar.AusgeliehenVon != null ? exemplar.AusgeliehenVon.Email : "vefügbar")}");
            }
        }
    }

    public List<Autor> GetAutoren()
    {
        return db.Autoren.ToList();
    }

    public void AutorenAnzeigen()
    {
        Console.WriteLine("Autoren:");

        foreach (var autor in db.Autoren)
        {
            Console.WriteLine($"{autor.Id}: {autor.Name} ({autor.Geburtsjahr})");
        }
    }

    public void BuchHinzufügen(Buch buch)
    {
        db.Bücher.Add(buch);
        db.SaveChanges();
    }

    public void MitgliedHinzufügen(string email)
    {
        db.Mitglieder.Add(new Mitglied { Email = email });
        db.SaveChanges();
    }
}