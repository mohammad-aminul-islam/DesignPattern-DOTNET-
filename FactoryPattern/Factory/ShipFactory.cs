
using FactoryPattern.Product;

namespace FactoryPattern.Factory;

public class ShipFactory : TransportFactory
{
    private readonly int _portNumber;

    public ShipFactory(int portNumber)
    {
        _portNumber = portNumber;
    }
    public override ITransport CreateTransport()
    {
        return new Ship(_portNumber);
    }
}
