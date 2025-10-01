using Microsoft.AspNetCore.Mvc;
using Payment.Application.DTOs;
using Payment.Application.Features.ProcessPayment;

namespace Payment.Api.Controllers;

[ApiController]
[Route("api/v1/payments")]
public sealed class PaymentsController : ControllerBase
{
    private readonly ProcessPaymentCommandHandler _handler;

    public PaymentsController(ProcessPaymentCommandHandler handler)
    {
        _handler = handler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentCommand command, CancellationToken cancellationToken)
    {
        var result = await _handler.HandleAsync(command, cancellationToken);
        return Ok(result);
    }
}
