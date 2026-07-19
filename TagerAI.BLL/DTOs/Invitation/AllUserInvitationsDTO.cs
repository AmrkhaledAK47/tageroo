using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.BLL.DTOs.Invitation
{
    public class AllUserInvitationsDTO
    {
        public string Email { get; set; }
        public string InvitedByUser { get; set; }
        public string InvitedByTenant { get; set; }
        public string status { get; set; }
        public string role { get; set; }
        public DateTimeOffset updatedAt { get; set; }
        public DateTimeOffset expiredAt { get; set; }
        public DateTimeOffset creeatedAt { get; set; }
    }
}
