interface IPaymentMethod
{
    void Pay(double amount);
}

class CreditCard : IPaymentMethod
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Bezahle {amount:F2} Euro mit Kreditkarte");
    }
}

class PayPal : IPaymentMethod
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Bezahle {amount:F2} Euro mit PayPal");
    }
}

class BankTransfer : IPaymentMethod
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Überweise {amount:F2} Euro per Banküberweisung");
    }
}