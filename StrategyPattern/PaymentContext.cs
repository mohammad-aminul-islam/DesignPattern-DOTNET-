namespace StrategyPattern;

public class PaymentContext
{
    private readonly IPaymentStrategy _strategy;
    public PaymentContext(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }

    public void HandleProcess(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(amount, 0, "Amount must be positive");
        _strategy.Pay(amount);
    }
}
