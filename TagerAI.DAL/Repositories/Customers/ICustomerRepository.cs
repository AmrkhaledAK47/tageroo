using TagerAI.Common.DTOs.Customer;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Customers;

public interface ICustomerRepository
{
    
    Task<Customer?> GetByIdAsync(Guid tenantId, Guid customerId);
    Task<Customer?> GetWithDetailsByIdAsync(Guid tenantId, Guid customerId);
    Task<PagedCustomersDto> GetPagedAsync(Guid tenantId, CustomerQueryDto query);

    /// <summary>
    /// Gets a customer by phone number within the specified tenant.
    /// </summary>
    Task<Customer?> GetByPhoneAsync(Guid tenantId, string phone);

    /// <summary>
    /// Adds a customer to the current unit of work.
    /// </summary>
    Task<Customer> CreateAsync(Customer customer);

    /// <summary>
    /// Marks a customer for update in the current unit of work.
    /// </summary>
    Task UpdateAsync(Customer customer);

    /// <summary>
    /// Updates the customer's last active timestamp in the current unit of work.
    /// Called whenever a new inbound message arrives from this customer.
    /// </summary>
    Task UpdateLastActiveAsync(Guid tenantId, Guid customerId, DateTimeOffset timestamp);
}
