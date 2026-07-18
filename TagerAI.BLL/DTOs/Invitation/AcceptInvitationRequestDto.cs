using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.BLL.DTOs.Invitation
{
    public class AcceptInvitationRequest
    {
        public string Token { get; set; } = default!;
        public string? Password { get; set; }
    }
}
