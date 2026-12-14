internal class Program
{
    private static void Main(string[] args)
    {
        Aufgabe7();
    }

    private static void Aufgabe7()
    {
        NotificationService emailService = new NotificationService(new EmailSender());
        NotificationService smsService = new NotificationService(new SmsSender());
        NotificationService pushService = new NotificationService(new PushNotificationSender());

        emailService.Notify("max@example.com", "Hallo Max!");
        smsService.Notify("015123456789", "Dein Paket kommt bald");
        pushService.Notify("Benutzer0815", "Du hast eine neue Nachricht");
    }

    static void Aufgabe5()
    {
        var document = new Document();
        var image = new Image();
        var printer = new Printer();

        PrintObject(document);
        PrintObject(image);
        PrintObject(printer);

        SaveObject(document, "document.pdf");
        SaveObject(image, "image.png");

        // Geht nicht:
        // SaveObject(printer, "drucker.druck");
    }


    static void PrintObject(IPrintable obj)
    {
        obj.Print();
    }

    static void SaveObject(ISaveable obj, string path)
    {
        obj.Save(path);
    }

    static void Aufgabe4()
    {
        IEmployee employee1 = new FullTimeEmployee("Max", 3500);
        IEmployee employee2 = new Freelancer("Lisa", 50, 80);

        List<IEmployee> employees = new List<IEmployee>
        {
            employee1,
            employee2
        };

        PrintSalaries(employees);
    }

    static void PrintSalaries(List<IEmployee> employees)
    {
        foreach (var employee in employees)
        {
            PrintSalary(employee);
        }
    }

    static void PrintSalary(IEmployee employee)
    {
        Console.WriteLine($"Gehalt des Mitarbeiters: {employee.CalculateSalary():F2} Euro");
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


    // private static void Aufgabe1()
    // {
    //     Invoice invoice = new Invoice();
    //     Report report = new Report();

    //     invoice.Print();
    //     report.Print();

    //     IPrintable printable = report;
    //     printable.Print();
    // }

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