using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.Common.DTOs.Customer
{
    public class CustomerChannelDto
    {
        public string ChannelType { get; set; } = string.Empty;
        public string? Username { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string ExternalChannelId { get; set; } = string.Empty;
    }
}
