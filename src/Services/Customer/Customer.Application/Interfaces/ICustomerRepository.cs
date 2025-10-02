using Customer.Application.DTOs;

namespace Customer.Application.Interfaces;

public interface ICustomerRepository
{
    Task<CustomerDto> CreateAsync(CustomerDto dto, CancellationToken cancellationToken = default);
    Task<CustomerDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
