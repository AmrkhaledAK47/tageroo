using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Jobs.OrderNotificationJob
{
    public interface IOrderNotificationJob
    {
       
        Task SendTrackingNotificationAsync(Guid tenantId, Guid id, Guid? conversationId);
    }
}
