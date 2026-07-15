using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.BLL.DTOs.Invitation
{
        public class CreateInvitationRequestDto
        {
            [EmailAddress]
            public required string Email { get; set; } = null!;
            public required string Role { get; set; } = null!;
        }
}
