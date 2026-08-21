using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.Common.GeneralResult;
using TagerAI.Common.DTOs.Customer;


namespace TagerAI.BLL.Services.CustomerTags
{
    public interface ICustomerTagService
    {
        Task<GeneralResult<List<CustomerTagDto>>> GetTagsAsync(Guid tenantId);
        Task<GeneralResult<CustomerTagDto>> CreateTagAsync(Guid tenantId, CreateCustomerTagDto dto);
        Task<GeneralResult<bool>> DeleteTagAsync(Guid tenantId, Guid tagId);
    }
}
