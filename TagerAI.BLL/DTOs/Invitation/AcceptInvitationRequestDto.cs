using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TagerAI.BLL.DTOs.Invitation
{
    public class AcceptInvitationRequestDto
    {
        
        public string? Password { get; set; }
        
        public string? ConfirmPassword { get; set; }
    }
}
