namespace StrategyPattern;

public interface IPaymentStrategy
{
    PaymentStrategy Name { get; }
    void Pay(decimal amount);
}
