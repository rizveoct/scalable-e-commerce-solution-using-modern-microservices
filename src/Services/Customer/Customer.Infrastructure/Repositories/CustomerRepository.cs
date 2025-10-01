using Customer.Application.DTOs;
using Customer.Application.Interfaces;
using Customer.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Customer.Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly CustomerDbContext _context;

    public CustomerRepository(CustomerDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerDto> CreateAsync(CustomerDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Domain.Entities.Customer(dto.Email, dto.FirstName, dto.LastName);
        _context.Customers.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return new CustomerDto(entity.Id, entity.Email, entity.FirstName, entity.LastName, entity.CreatedOn);
    }

    public async Task<CustomerDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
        return entity is null ? null : new CustomerDto(entity.Id, entity.Email, entity.FirstName, entity.LastName, entity.CreatedOn);
    }
}
