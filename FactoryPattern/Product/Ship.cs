using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryPattern.Product;

internal class Ship : ITransport
{
    private readonly int _portNumber;

    public Ship(int portNumber)
    {
        _portNumber = portNumber;
    }
    public bool Deliver(int distance)
    {
        Console.WriteLine($"Ship will deliver the goods over {distance} km. Docking port: {_portNumber}");
        return true;
    }
}
