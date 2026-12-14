interface IMessageSender
{
    void SendMessage(string recipient, string message);
}

class EmailSender : IMessageSender
{
    public void SendMessage(string recipient, string message)
    {
        Console.WriteLine($"Email an {recipient}: {message}");
    }
}

class SmsSender : IMessageSender
{
    public void SendMessage(string recipient, string message)
    {
        Console.WriteLine($"SMS an {recipient}: {message}");
    }
}

class PushNotificationSender : IMessageSender
{
    public void SendMessage(string recipient, string message)
    {
        Console.WriteLine($"Push-Nachricht an {recipient}: {message}");
    }
}

class NotificationService
{
    private IMessageSender messageSender;

    // Dependency Injection: Die Abhängigkeit wird von außen
    // zugeführt
    public NotificationService(IMessageSender messageSender)
    {
        this.messageSender = messageSender;
    }

    public void Notify(string recipient, string message)
    {
        messageSender.SendMessage(recipient, message);
    }
}