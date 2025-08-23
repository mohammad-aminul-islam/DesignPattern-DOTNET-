using FactoryPattern.Product;

namespace FactoryPattern.Factory;

public abstract class TransportFactory
{
    public abstract ITransport CreateTransport();
    void DeliverGoods(int distance)
    {
        var transport = CreateTransport();
        transport.Deliver(distance);
    }
}
