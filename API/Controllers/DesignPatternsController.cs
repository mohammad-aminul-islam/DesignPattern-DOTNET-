using API.Dtos;
using Microsoft.AspNetCore.Mvc;
using StateDesignPattern;
using StrategyPattern;

namespace API.Controllers;

[ApiController]
[Route("[controller]")]
public class DesignPatternsController : ControllerBase
{
    private readonly ILogger<DesignPatternsController> _logger;

    public DesignPatternsController(ILogger<DesignPatternsController> logger)
    {
        _logger = logger;
    }

    [HttpPost("strategy-pattern/payment")]
    public IActionResult Payment(PaymentCreateDto payment,
        [FromServices] PaymentService paymentService)
    {
        paymentService.Pay(payment.payment_strategy, payment.amount);
        return Ok();
    }


    [HttpPost("state-pattern/document")]
    public IActionResult DocumentUpdate(PaymentCreateDto payment,
        [FromServices] DocumentContext document)
    {
        document.Approve();
        return Ok();
    }

}
