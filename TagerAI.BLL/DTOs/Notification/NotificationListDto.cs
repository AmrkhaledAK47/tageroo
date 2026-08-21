using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Notification
{
    public class NotificationListDto
    {
        public List<NotificationDto> Items { get; set; } = new();
        public int UnreadCount { get; set; }
        public int TotalCount { get; set; }
    }
}
