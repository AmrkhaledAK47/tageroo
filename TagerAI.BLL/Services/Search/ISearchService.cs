using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Search;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Search
{
    public interface ISearchService
    {
        Task<GeneralResult<SearchResultDto>> SearchAsync(Guid tenantId, string query);
    }
}
