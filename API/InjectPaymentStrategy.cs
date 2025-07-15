using StrategyPattern;

namespace API;

public static class InjectPaymentStrategy
{
    public static IServiceCollection AddPaymentStrategy(this IServiceCollection services)
    {
        services.AddScoped<IPaymentStrategy, CreditCardPayment>();
        services.AddScoped<IPaymentStrategy, PayPalPayment>();
        services.AddScoped<IPaymentStrategy, BKashPayment>();
        services.AddScoped<PaymentStrategyFactory>();
        services.AddScoped<PaymentService>();
        return services;
    }
}
