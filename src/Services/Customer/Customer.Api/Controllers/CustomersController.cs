using Customer.Application.DTOs;
using Customer.Application.Features.RegisterCustomer;
using Customer.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Customer.Api.Controllers;

[ApiController]
[Route("api/v1/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly RegisterCustomerCommandHandler _registerHandler;
    private readonly ICustomerRepository _repository;

    public CustomersController(RegisterCustomerCommandHandler registerHandler, ICustomerRepository repository)
    {
        _registerHandler = registerHandler;
        _repository = repository;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterCustomerCommand command, CancellationToken cancellationToken)
    {
        var customer = await _registerHandler.HandleAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetByEmail), new { email = customer.Email }, customer);
    }

    [HttpGet]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByEmailAsync(email, cancellationToken);
        return customer is null ? NotFound() : Ok(customer);
    }
}
