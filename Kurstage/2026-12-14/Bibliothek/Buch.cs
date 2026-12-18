class Buch
{
    public int Id { get; set; }

    public string Titel { get; set; }

    public List<Autor> Autoren { get; set; }

    public List<Exemplar> Exemplare { get; set; }
}