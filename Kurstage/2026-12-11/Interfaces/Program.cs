internal class Program
{
    private static void Main(string[] args)
    {
    }

    static void Beispiele()
    {
        ISwitchable switchable1 = new Television();
        ISwitchable switchable2 = new Computer();

        switchable1.TurnOn();
        switchable1.TurnOff();

        switchable2 = switchable1;

        switchable2.TurnOn();
        switchable2.TurnOff();

        StartDevice(new Computer());
        StartDevice(new Television());
    }

    static void StartDevice(ISwitchable device)
    {
        device.TurnOn();
    }
}