using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Invitation
{
    public class AcceptInvitationResult
    {

        public bool Success { get; set; }
        public string? Error { get; set; }
        //public Invitation? Invitation { get; set; }
        public ApplicationUser? User { get; set; }

        public bool UserIsExisted { get; set; }
    }
}

