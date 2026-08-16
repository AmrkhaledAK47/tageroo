using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.DTOs.Channels
{
    public class ConversationTagDto
    {
        public record TagDto(Guid Id, string Name, string Color, bool IsSystem);

        public record CreateTagDto(string Name, string Color);
        public record ConTagId(Guid ConId, Guid tagId);

        public record AssignTagDto(); // reserved for future manual-path fields; source/confidence are not client-settable
    }
}
