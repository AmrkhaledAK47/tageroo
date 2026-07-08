using TagerAI.DAL.Data.Models.Invitation;

namespace TagerAI.BLL.DTOs
{
    public class InvitationResponseDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        

    }
}
    
