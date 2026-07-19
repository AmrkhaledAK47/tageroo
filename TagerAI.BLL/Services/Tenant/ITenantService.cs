using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Account.Auth;
using TagerAI.BLL.DTOs.Tenant;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.BLL.Services.Tenants
{
    public interface ITenantService
    {
        Task<GeneralResult<List<TenantSummaryDto>>> GetUserTenantsAsync(Guid userId);
        Task<GeneralResult<AuthResponseDto>> CreateTenantAsync(Guid userId, CreateTenantRequestDto dto);
        Task<GeneralResult<AuthResponseDto>> SwitchTenantAsync(Guid userId, Guid tenantId);
        Task AddUserToTenantAsync(Guid userId, Guid tenantId, string Role);
        Task<Tenant> GetTenantByIdAsync(Guid TenantId);


    }
}
