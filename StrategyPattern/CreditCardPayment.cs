namespace StrategyPattern;

public class CreditCardPayment : IPaymentStrategy
{
    public PaymentStrategy Name => PaymentStrategy.CreditCard;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid from Credit card {amount}.");
    }
}
