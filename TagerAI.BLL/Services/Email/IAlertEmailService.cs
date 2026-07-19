using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Services.Email
{
    public interface IAlertEmailService
    {
        Task SendMorningAlertSnapshotAsync(
            Guid tenantId,
            string merchantEmail,
            string merchantName,
            string storeName);
    }
}
