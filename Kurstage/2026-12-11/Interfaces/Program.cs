internal class Program
{
    private static void Main(string[] args)
    {
        Aufgabe3();
    }

    static void Aufgabe3()
    {
        Eagle eagle = new Eagle();
        Fish fish = new Fish();
        Duck duck = new Duck();

        eagle.Fly();

        fish.Swim();

        duck.Fly();
        duck.Swim();

        MakeItFly(eagle);
        MakeItFly(duck);
        
        // Kompilierfehler: Typ passt nicht, Fish implementiert IFlyable nicht
        //MakeItFly(fish);
    }

    static void MakeItFly(IFlyable animal)
    {
        animal.Fly();
    }

    static void Aufgabe2()
    {
        ProcessPayment(new CreditCard(), 49.99);
        ProcessPayment(new PayPal(), 29.99);
        ProcessPayment(new BankTransfer(), 99.99);
    }

    static void ProcessPayment(IPaymentMethod paymentMethod, double amount)
    {
        paymentMethod.Pay(amount);
    }


    private static void Aufgabe1()
    {
        Invoice invoice = new Invoice();
        Report report = new Report();

        invoice.Print();
        report.Print();

        IPrintable printable = report;
        printable.Print();
    }

    // static void Beispiele()
    // {
    //     ISwitchable switchable1 = new Television();
    //     ISwitchable switchable2 = new Computer();

    //     switchable1.TurnOn();
    //     switchable1.TurnOff();

    //     switchable2 = switchable1;

    //     switchable2.TurnOn();
    //     switchable2.TurnOff();

    //     StartDevice(new Computer());
    //     StartDevice(new Television());
    // }

    // static void StartDevice(ISwitchable device)
    // {
    //     device.TurnOn();
    // }
}