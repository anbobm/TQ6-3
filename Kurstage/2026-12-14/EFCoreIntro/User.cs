class User
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public int GruppeId { get; set; }

    public Gruppe Gruppe { get; set; }
}

class Gruppe
{
    public int Id { get; set; }

    public string Name { get; set; }

    public DateTime ErstelltAm { get; set; }

    public List<User> Users { get; set; }
}