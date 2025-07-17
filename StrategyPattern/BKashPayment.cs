namespace StrategyPattern;

public class BKashPayment : IPaymentStrategy
{
    public PaymentStrategy Name => PaymentStrategy.BKash;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid  {amount} from {Name}");
    }
}
