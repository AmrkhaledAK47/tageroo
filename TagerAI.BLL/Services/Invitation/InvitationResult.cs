using TagerAI.DAL.Data.Models.Invitation;


namespace TagerAI.BLL
{
    public class InvitationResult
    {
        public bool Success { get; set; }
        public string? Messege { get; set; }
        public string? Error { get; set; }
        //public Invitation? Invitation { get; set; }
        public string? RawToken { get; set; }
    }
}
