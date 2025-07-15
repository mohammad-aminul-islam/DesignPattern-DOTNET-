using StrategyPattern;

namespace API
{
    public class PaymentCreateDto
    {
        public PaymentStrategy payment_strategy { get; set; }
        public decimal amount { get; set; }
    }
}
