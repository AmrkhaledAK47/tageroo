using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.Common.DTOs.Customer;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Customers
{
    public interface ICustomerService
    {
        Task<GeneralResult<PagedCustomersDto>> GetCustomersAsync(Guid tenantId, CustomerQueryDto query);
        Task<GeneralResult<CustomerProfileDto>> GetCustomerProfileAsync(Guid tenantId, Guid customerId);
        Task<GeneralResult<bool>> UpdateNotesAsync(Guid tenantId, Guid customerId, UpdateCustomerNotesDto dto);
        Task<GeneralResult<bool>> UpdateTagsAsync(Guid tenantId, Guid customerId, UpdateCustomerTagsDto dto);

        Task<GeneralResult<CustomerProfileDto>> UpdateProfileAsync(Guid tenantId, Guid customerId, UpdateCustomerProfileDto dto);
    }
}
