using StrategyPattern;

namespace API.Dtos
{
    public class PaymentCreateDto
    {
        public PaymentStrategy payment_strategy { get; set; }
        public decimal amount { get; set; }
    }
}
