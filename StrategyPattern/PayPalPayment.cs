namespace StrategyPattern;

public class PayPalPayment : IPaymentStrategy
{
    public PaymentStrategy Name => PaymentStrategy.PayPal;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid from PayPal card {amount}.");
    }
}
