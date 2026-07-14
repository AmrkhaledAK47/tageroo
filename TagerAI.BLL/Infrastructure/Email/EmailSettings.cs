using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Infrastructure.Email
{
    public class EmailSettings
    {
        public string Host { get; set; } = default!;
        public int Port { get; set; }

        public string From { get; set; } = default!;

        public string FrontendBaseUrl { get; set; } = default!;

        public string? Username { get; set; }

        public string? Password { get; set; }
    }
}
