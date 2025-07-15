using System.Drawing;

namespace StrategyPattern;

public class PaymentService
{
    private readonly PaymentStrategyFactory _paymentStrategyFactory;

    public PaymentService(PaymentStrategyFactory paymentStrategyFactory)
    {
        _paymentStrategyFactory = paymentStrategyFactory;
    }


    public void Pay(PaymentStrategy strategy, decimal amount)
    {
        var paymentMethod = _paymentStrategyFactory.GetStrategy(strategy);
        paymentMethod.Pay(amount);
    }
}
