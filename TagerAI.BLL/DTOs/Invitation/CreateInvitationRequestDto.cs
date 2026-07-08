using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Invitation
{
        public class CreateInvitationRequestDto
        {
            public string Email { get; set; } = null!;
            public string Role { get; set; } = null!;
        }
}
