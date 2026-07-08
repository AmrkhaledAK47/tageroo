using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Customers;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(Guid tenantId, Guid customerId)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(customer => customer.TenantId == tenantId && customer.Id == customerId);
    }

    public async Task<Customer?> GetByPhoneAsync(Guid tenantId, string phone)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(customer => customer.TenantId == tenantId && customer.Phone == phone);
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);

        return customer;
    }

    public Task UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);

        return Task.CompletedTask;
    }

    public async Task UpdateLastActiveAsync(Guid tenantId, Guid customerId, DateTimeOffset timestamp)
    {
        var customer = _context.Customers.Local
            .FirstOrDefault(current => current.TenantId == tenantId && current.Id == customerId)
            ?? await GetByIdAsync(tenantId, customerId);

        if (customer is null)
        {
            return;
        }

        customer.LastActiveAt = timestamp;
    }
}
