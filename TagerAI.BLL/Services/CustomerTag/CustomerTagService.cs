using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.Common.DTOs.Customer;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.CustomerTags
{
    public class CustomerTagService : ICustomerTagService
    {
        private readonly AppDbContext _context;

        public CustomerTagService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GeneralResult<List<CustomerTagDto>>> GetTagsAsync(Guid tenantId)
        {
            var tags = await _context.CustomerTags
                .Where(t => t.TenantId == tenantId && t.DeletedAt == null)
                .OrderBy(t => t.Name)
                .Select(t => new CustomerTagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Color = t.Color
                })
                .ToListAsync();

            return GeneralResult<List<CustomerTagDto>>.Ok(tags);
        }

        public async Task<GeneralResult<CustomerTagDto>> CreateTagAsync(
            Guid tenantId, CreateCustomerTagDto dto)
        {
            var exists = await _context.CustomerTags
                .AnyAsync(t => t.TenantId == tenantId &&
                              t.Name.ToLower() == dto.Name.ToLower() &&
                              t.DeletedAt == null);

            if (exists)
                return GeneralResult<CustomerTagDto>.Fail(
                    Errors.Conflict("A tag with this name already exists", "TagAlreadyExists"));

            var now = DateTimeOffset.UtcNow;

            // FIXED: matches your CustomerTag model exactly
            var tag = new CustomerTag
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = dto.Name,
                Color = dto.Color,
                CreatedAt = now,
                UpdatedAt = now
                // CreatedBy and UpdatedBy are nullable — set if you have user context
            };

            _context.CustomerTags.Add(tag);
            await _context.SaveChangesAsync();

            return GeneralResult<CustomerTagDto>.Ok(new CustomerTagDto
            {
                Id = tag.Id,
                Name = tag.Name,
                Color = tag.Color
            });
        }

        public async Task<GeneralResult<bool>> DeleteTagAsync(Guid tenantId, Guid tagId)
        {
            var tag = await _context.CustomerTags
                .FirstOrDefaultAsync(t => t.Id == tagId &&
                                          t.TenantId == tenantId &&
                                          t.DeletedAt == null);

            if (tag == null)
                return GeneralResult<bool>.Fail(
                    Errors.NotFound("Tag not found", "TagNotFound"));

            // FIXED: soft delete by setting DeletedAt — matches ISoftDeletable pattern
            tag.DeletedAt = DateTimeOffset.UtcNow;
            tag.UpdatedAt = DateTimeOffset.UtcNow;
            await _context.SaveChangesAsync();

            return GeneralResult<bool>.Ok(true);
        }
    }
}