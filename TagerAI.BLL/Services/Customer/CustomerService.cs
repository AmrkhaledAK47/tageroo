using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.Common.DTOs.Customer;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.CRM.Enums;
using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Repositories.Customers;

namespace TagerAI.BLL.Services.Customers
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly AppDbContext _context;

        public CustomerService(ICustomerRepository customerRepository, AppDbContext context)
        {
            _customerRepository = customerRepository;
            _context = context;
        }

        public async Task<GeneralResult<PagedCustomersDto>> GetCustomersAsync(
            Guid tenantId, CustomerQueryDto query)
        {
            var result = await _customerRepository.GetPagedAsync(tenantId, query);
            return GeneralResult<PagedCustomersDto>.Ok(result);
        }

        public async Task<GeneralResult<CustomerProfileDto>> GetCustomerProfileAsync(
            Guid tenantId, Guid customerId)
        {
            var customer = await _customerRepository.GetWithDetailsByIdAsync(tenantId, customerId);

            if (customer == null)
                return GeneralResult<CustomerProfileDto>.Fail(
                    Errors.NotFound("Customer not found", "CustomerNotFound"));

            // FIXED: LifetimeValue computed from Orders since not stored on Customer
            var lifetimeValue = customer.Orders
                .Where(o => o.CurrentState != "cancelled")
                .Sum(o => o.TotalAmount);

            // FIXED: Status derived from business logic since not stored on Customer
            var status = CustomerRepository.DeriveStatus(customer.LastActiveAt, customer.TotalOrders);

            var recentOrders = customer.Orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new CustomerOrderSummaryDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CurrentState = o.CurrentState,
                    TotalAmount = o.TotalAmount,
                    CreatedAt = o.CreatedAt,
                    ItemsSummary = o.OrderItems
                        .Select(i => $"{i.ProductName} x{i.Quantity}" +
                                     (i.SizeLabel != null ? $" ({i.SizeLabel})" : ""))
                        .ToList()
                })
                .ToList();

            var insights = await _context.CustomerInsights
            .Where(ci => ci.TenantId == tenantId && ci.CustomerId == customerId)
            .OrderByDescending(ci => ci.UpdatedAt)
            .ToListAsync();

            var profile = new CustomerProfileDto
            {
                Id = customer.Id,
                Name = customer.Name ?? string.Empty,
                Phone = customer.Phone,
                Email = customer.Email,
                Address = customer.Address,
                City = customer.City,
                Notes = customer.Notes,
                TotalOrders = customer.Orders.Count(o => o.CurrentState != "cancelled"),
                LifetimeValue = lifetimeValue,
                LastActiveAt = customer.LastActiveAt,
                CreatedAt = customer.CreatedAt,
                Status = status,
                NameSource = customer.NameSource,
                PhoneSource = customer.PhoneSource,
                AddressSource = customer.AddressSource,
                NotesSource = customer.NotesSource,
                NotesEn = customer.NotesEn,
                NotesAr = customer.NotesAr,
                Tags = customer.TagRelations
                .Where(r => r.Tag.DeletedAt == null)
                .Select(r => new CustomerAppliedTagDto  
                {
                    TagId = r.TagId,
                    Name = r.Tag.Name,
                    Color = r.Tag.Color,                  
                    Source = r.Source,
                    AiConfidence = r.AiConfidence
                })
                .ToList(),
                Insights = insights
                    .Select(ci => new CustomerInsightDto
                    {
                        Key = ci.InsightKey,
                        Value = ci.InsightValue,
                        Confidence = ci.Confidence,
                        UpdatedAt = ci.UpdatedAt
                    })
                    .ToList(),
                RecentOrders = recentOrders,
                Channels = customer.Channels
                    .Select(ch => new CustomerChannelDto
                    {
                        ChannelType = ch.ChannelType,
                        Username = ch.Username,
                        ProfilePictureUrl = ch.ProfilePictureUrl,
                        ExternalChannelId = ch.ExternalChannelId
                    })
                    .ToList()
            };

            return GeneralResult<CustomerProfileDto>.Ok(profile);
        }

        public async Task<GeneralResult<bool>> UpdateNotesAsync(
    Guid tenantId, Guid customerId, UpdateCustomerNotesDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(tenantId, customerId);
            if (customer == null)
                return GeneralResult<bool>.Fail(
                    Errors.NotFound("Customer not found", "CustomerNotFound"));

            customer.Notes = dto.Notes;
            customer.NotesSource = CustomerFieldSources.Manual; 
            customer.UpdatedAt = DateTimeOffset.UtcNow;
            await _context.SaveChangesAsync();

            return GeneralResult<bool>.Ok(true);
        }

        public async Task<GeneralResult<bool>> UpdateTagsAsync(
            Guid tenantId, Guid customerId, UpdateCustomerTagsDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(tenantId, customerId);
            if (customer == null)
                return GeneralResult<bool>.Fail(
                    Errors.NotFound("Customer not found", "CustomerNotFound"));

            // FIXED: CustomerTagRelations is the DbSet name — check yours
            // The relation model is CustomerTagRelation
            // Remove existing relations for this customer under this tenant
            var existingRelations = await _context.CustomerTagRelations
                .Where(r => r.CustomerId == customerId && r.TenantId == tenantId)
                .ToListAsync();

            _context.CustomerTagRelations.RemoveRange(existingRelations);

            var now = DateTimeOffset.UtcNow;
            foreach (var tagId in dto.TagIds)
            {
                // Verify tag belongs to this tenant and is not deleted
                var tagExists = await _context.CustomerTags
                    .AnyAsync(t => t.Id == tagId &&
                                   t.TenantId == tenantId &&
                                   t.DeletedAt == null);

                if (!tagExists) continue;

                _context.CustomerTagRelations.Add(new CustomerTagRelation
                {
                    CustomerId = customerId,
                    TenantId = tenantId,
                    TagId = tagId,
                    // FIXED: uses your enum constant CustomerTagSources.Manual
                    Source = CustomerTagSources.Manual,
                    AppliedAt = now
                });
            }

            await _context.SaveChangesAsync();
            return GeneralResult<bool>.Ok(true);
        }
        public async Task<GeneralResult<CustomerProfileDto>> UpdateProfileAsync(
    Guid tenantId, Guid customerId, UpdateCustomerProfileDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(tenantId, customerId);
            if (customer == null)
                return GeneralResult<CustomerProfileDto>.Fail(
                    Errors.NotFound("Customer not found", "CustomerNotFound"));

            // Only update fields that were provided — null means keep existing
            if (dto.Name is not null)
            {
                customer.Name = dto.Name.Trim() == "" ? null : dto.Name.Trim();
                customer.NameSource = CustomerFieldSources.Manual; // any manual edit always wins and marks the field as manual again
            }

            if (dto.Phone is not null)
            {
                var newPhone = dto.Phone.Trim() == "" ? null : dto.Phone.Trim();
                if (newPhone != null && newPhone != customer.Phone)
                {
                    var existingCustomerWithPhone = await _customerRepository.GetByPhoneAsync(tenantId, newPhone);
                    if (existingCustomerWithPhone != null && existingCustomerWithPhone.Id != customerId)
                    {
                        return GeneralResult<CustomerProfileDto>.Fail(
                            Errors.Conflict("This phone number is already registered to another customer.", "DuplicatePhone"));
                    }
                }
                customer.Phone = newPhone;
                customer.PhoneSource = CustomerFieldSources.Manual;
            }

            if (dto.Email is not null)

                customer.Email = dto.Email.Trim() == string.Empty ? null : dto.Email.Trim();


            if (dto.City is not null)
                customer.City = dto.City.Trim() == string.Empty ? null : dto.City.Trim();
                

            customer.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            // Return the updated profile
            return await GetCustomerProfileAsync(tenantId, customerId);
        }
    }
}
