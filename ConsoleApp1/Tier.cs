public class Tier
{
    public string Name { get; }

    public Tier(string name)
    {
        Name = name;
    }

    public void SagHallo()
    {
        Console.WriteLine($"Hallo, ich bin {Name}!");
    }

    public virtual void LautGeben()
    {
        Console.WriteLine("Das Tier macht ein Geräusch.");
    }
}

public class Hund : Tier
{
    public string Rasse { get; set; }

    public Hund(string name, string rasse) : base(name)
    {
        Rasse = rasse;
    }

    public override void LautGeben()
    {
        Console.WriteLine("Der Hund bellt.");
    }
}

public class Katze : Tier
{
    public Katze(string name) : base(name)
    {
    }

    public override void LautGeben()
    {
        Console.WriteLine("Die Katze miaut.");
    }
}
