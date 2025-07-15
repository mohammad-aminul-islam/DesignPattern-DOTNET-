namespace StrategyPattern;

public class PaymentStrategyFactory
{
    private readonly IEnumerable<IPaymentStrategy> _paymentStrategies;

    public PaymentStrategyFactory(IEnumerable<IPaymentStrategy> paymentStrategies)
    {
        _paymentStrategies = paymentStrategies;
    }

    public IPaymentStrategy GetStrategy(PaymentStrategy strategyName)
    {
        var strategy = _paymentStrategies.FirstOrDefault(x => x.Name == strategyName);
        if (strategy == null)
            throw new Exception("This payment method is not found");
        return strategy;
    }
}
