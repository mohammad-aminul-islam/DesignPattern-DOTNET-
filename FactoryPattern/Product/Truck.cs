namespace FactoryPattern.Product;

internal class Truck : ITransport
{
    private readonly string _driverName;

    public Truck(string driverName)
    {
        _driverName = driverName;
    }
    public bool Deliver(int distance)
    {
        Console.WriteLine($"Truck will deliver the goods over {distance} km. Delivery driver {_driverName}");
        return true;
    }
}
