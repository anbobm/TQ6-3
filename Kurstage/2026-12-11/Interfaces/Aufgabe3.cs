interface ISwimmable
{
    void Swim();
}

interface IFlyable
{
    void Fly();
}

class Duck : ISwimmable, IFlyable
{
    public void Fly()
    {
        Console.WriteLine("Die Ente fliegt");
    }

    public void Swim()
    {
        Console.WriteLine("Die Ente schwimmt");
    }
}

class Fish : ISwimmable
{
    public void Swim()
    {
        Console.WriteLine("Der Fisch schwimmt");
    }
}

class Eagle : IFlyable
{
    public void Fly()
    {
        Console.WriteLine("Der Adler fliegt");
    }
}