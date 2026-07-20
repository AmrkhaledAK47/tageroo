using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.BLL.DTOs.Invitation
{
    public class ManipulateInvitationDTO
    {
        [EmailAddress]
        public required string email { get; set; }

        public required string role { get; set; }
    }
}
