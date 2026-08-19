using Microsoft.EntityFrameworkCore;
using TagerAI.Common.DTOs.Customer;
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
    public async Task<Customer?> GetWithDetailsByIdAsync(Guid tenantId, Guid customerId)
    {
        return await _context.Customers
            .Include(c => c.TagRelations)
                .ThenInclude(r => r.Tag)
            .Include(c => c.Channels)
            .Include(c => c.Orders.Where(o => o.TenantId == tenantId))
                .ThenInclude(o => o.OrderItems)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c =>
                c.TenantId == tenantId &&
                c.Id == customerId &&
                c.DeletedAt == null);
    }


    public async Task<PagedCustomersDto> GetPagedAsync(Guid tenantId, CustomerQueryDto query)
    {
        var q = _context.Customers
            .Where(c => c.TenantId == tenantId && c.DeletedAt == null);

        // Search by name, phone or email
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.ToLower().Trim();
            q = q.Where(c =>
                (c.Name != null && c.Name.ToLower().Contains(search)) ||
                (c.Phone != null && c.Phone.Contains(search)) ||
                (c.Email != null && c.Email.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(query.Tag))
        {
            q = q.Where(c => c.TagRelations
                .Any(r => r.Tag.Name.ToLower() == query.Tag.ToLower()
                       && r.Tag.DeletedAt == null));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var now = DateTimeOffset.UtcNow;
            var activeCutoff = now.AddDays(-30);
            var riskCutoff = now.AddDays(-60);

            q = query.Status.ToLower() switch
            {
                "new" => q.Where(c => c.Orders.Count(o => o.CurrentState != "cancelled") == 0),
                "loyal" => q.Where(c => c.Orders.Count(o => o.CurrentState != "cancelled") >= 5),
                "active" => q.Where(c =>
                    c.Orders.Count(o => o.CurrentState != "cancelled") < 5 &&
                    c.LastActiveAt != null &&
                    c.LastActiveAt > activeCutoff),

                "at_risk" => q.Where(c =>
                    c.Orders.Count(o => o.CurrentState != "cancelled") < 5 &&
                    c.LastActiveAt != null &&
                    c.LastActiveAt <= riskCutoff),

                "inactive" => q.Where(c =>
                    c.Orders.Count(o => o.CurrentState != "cancelled") < 5 &&
                    (
                        c.LastActiveAt == null ||
                        (c.LastActiveAt < activeCutoff &&
                         c.LastActiveAt > riskCutoff)
                    )),

                _ => q
            };
        }

        // Sort — LifetimeValue does not exist on Customer model
        // so we sort by Orders sum for lifetime_value
        // and derive active status from LastActiveAt for status sort
        q = query.SortBy switch
        {
            "name" => query.SortDir == "asc"
                ? q.OrderBy(c => c.Name)
                : q.OrderByDescending(c => c.Name),
            "total_orders" => query.SortDir == "asc"
                ? q.OrderBy(c => c.Orders.Count(o => o.CurrentState != "cancelled"))
                : q.OrderByDescending(c => c.Orders.Count(o => o.CurrentState != "cancelled")),
            "lifetime_value" => query.SortDir == "asc"
                ? q.OrderBy(c => c.Orders
                    .Where(o => o.CurrentState != "cancelled")
                    .Sum(o => o.TotalAmount))
                : q.OrderByDescending(c => c.Orders
                    .Where(o => o.CurrentState != "cancelled")
                    .Sum(o => o.TotalAmount)),
            _ => query.SortDir == "asc"
                ? q.OrderBy(c => c.LastActiveAt)
                : q.OrderByDescending(c => c.LastActiveAt)
        };

        var totalCount = await q.CountAsync();

        var customers = await q
            .Include(c => c.TagRelations)
                .ThenInclude(r => r.Tag)
            .Include(c => c.Orders)
            .AsSplitQuery() 
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        // Map to DTOs in memory so we can compute derived fields
        var items = customers.Select(c =>
        {
            // Compute lifetime value from orders since it is not stored on Customer
            var lifetimeValue = c.Orders
                .Where(o => o.CurrentState != "cancelled")
                .Sum(o => o.TotalAmount);

            // Derive status from LastActiveAt since Customer has no Status column
            var status = DeriveStatus(c.LastActiveAt, c.TotalOrders);

            return new CustomerListItemDto
            {
                Id = c.Id,
                Name = c.Name ?? string.Empty,
                Phone = c.Phone,
                Email = c.Email,
                City = c.City,
                TotalOrders = c.Orders.Count(o => o.CurrentState != "cancelled"),
                LifetimeValue = lifetimeValue,
                LastActiveAt = c.LastActiveAt,
                Status = status,
                // FIXED: TagRelations and r.Tag
                Tags = c.TagRelations
                    .Where(r => r.Tag.DeletedAt == null)
                    .Select(r => r.Tag.Name)
                    .ToList()
            };
        }).ToList();

        return new PagedCustomersDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }
    public static string DeriveStatus(DateTimeOffset? lastActiveAt, int totalOrders)
    {
        if (totalOrders >= 5) return "vip";

        if (lastActiveAt == null) return "inactive";

        var daysSinceActive = (DateTimeOffset.UtcNow - lastActiveAt.Value).TotalDays;

        if (daysSinceActive <= 35) return "active";
        if (daysSinceActive >= 90) return "at_risk";

        return "inactive";
    }
}
