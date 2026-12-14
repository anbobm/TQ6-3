interface IPrintable
{
    void Print();
}

interface ISaveable
{
    void Save(string path);
}

class Document : IPrintable, ISaveable
{
    public void Print()
    {
        Console.WriteLine("Dokument wird gedruckt");
    }

    public void Save(string path)
    {
        Console.WriteLine($"Dokument wird unter {path} gespeichert");
    }
}

class Image : IPrintable, ISaveable
{
    public void Print()
    {
        Console.WriteLine("Bild wird gedruckt");
    }

    public void Save(string path)
    {
        Console.WriteLine($"Bild wird unter {path} gespeichert");
    }
}

class Printer : IPrintable
{
    public void Print()
    {
        Console.WriteLine("Drucker druckt eine Testseite");
    }
}
