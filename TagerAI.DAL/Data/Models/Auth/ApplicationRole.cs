using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.DAL.Data.Models.Auth
{
    public class ApplicationRole:IdentityRole
    {
        public string? Desciption { get; set; }
    }
}
