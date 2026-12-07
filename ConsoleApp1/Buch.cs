class Buch
{
    public string Titel;

    public string Autor;

    public Buch(string titel, string autor)
    {
        this.Titel = titel;
        this.Autor = autor;
    }

    public Buch(string titel) : this(titel, "Unbekannt")
    {
    }
}