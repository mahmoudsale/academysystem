using Academy.Models.Models;

namespace Academy.Model.Dto.User
{
    public class PasswordResetTokenDto : EntityBase
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public int UserId { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }

    }
}