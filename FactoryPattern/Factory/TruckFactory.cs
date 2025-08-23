using FactoryPattern.Product;

namespace FactoryPattern.Factory;

public class TruckFactory : TransportFactory
{
    private readonly string _driverName;

    public TruckFactory(string driverName)
    {
        _driverName = driverName;
    }
    public override ITransport CreateTransport()
    {
        return new Truck(_driverName);
    }
}
