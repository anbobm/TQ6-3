class Exemplar
{
    public int Id { get; set; }

    public DateTime? AusgeliehenAm { get; set; }

    public int BuchId { get; set; }

    public int? AusgeliehenVonId { get; set; }

    public Buch Buch { get; set; }

    public Mitglied AusgeliehenVon { get; set; }
}