using Customer.Application.DTOs;
using Customer.Application.Interfaces;

namespace Customer.Application.Features.RegisterCustomer;

public sealed class RegisterCustomerCommand
{
    public string Email { get; init; } = default!;
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
}

public sealed class RegisterCustomerCommandHandler
{
    private readonly ICustomerRepository _repository;

    public RegisterCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto> HandleAsync(RegisterCustomerCommand command, CancellationToken cancellationToken)
    {
        var dto = new CustomerDto(Guid.NewGuid(), command.Email, command.FirstName, command.LastName, DateTime.UtcNow);
        return await _repository.CreateAsync(dto, cancellationToken);
    }
}
