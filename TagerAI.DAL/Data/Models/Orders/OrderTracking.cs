using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.DAL.Data.Models.Orders
{
    public class OrderTracking : IAuditableEntity
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public  Order ?Order { get; set; }
        public StatusOptions status { get; set; } = StatusOptions.OrderReceived; 
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}

