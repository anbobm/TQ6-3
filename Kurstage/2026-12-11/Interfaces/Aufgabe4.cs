interface IEmployee
{
    double CalculateSalary();
}

class FullTimeEmployee : IEmployee
{
    public string Name { get; set; }

    public double Monatsgehalt { get; set; }

    public FullTimeEmployee(string name, double monatsgehalt)
    {
        Name = name;
        Monatsgehalt = monatsgehalt;
    }

    public double CalculateSalary()
    {
        return Monatsgehalt;
    }
}

class Freelancer : IEmployee
{
    public string Name { get; set; }

    public double Stundenlohn { get; set; }

    public double GearbeiteteStunden { get; set; }

    public Freelancer(string name, double stundenlohn, double gearbeiteteStunden)
    {
        Name = name;
        Stundenlohn = stundenlohn;
        GearbeiteteStunden = gearbeiteteStunden;
    }

    public double CalculateSalary()
    {
        return GearbeiteteStunden * Stundenlohn;
    }
}