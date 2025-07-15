using Microsoft.AspNetCore.Mvc;
using StateDesignPattern;
using StrategyPattern;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PaymentController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<PaymentController> _logger;

        public PaymentController(ILogger<PaymentController> logger)
        {
            _logger = logger;
        }

        [HttpPost(Name = "Payment")]
        public IActionResult Get(PaymentCreateDto payment,
            [FromServices] PaymentService paymentService)
        {
            paymentService.Pay(payment.payment_strategy, payment.amount);
            return Ok();
        }
    }
}
