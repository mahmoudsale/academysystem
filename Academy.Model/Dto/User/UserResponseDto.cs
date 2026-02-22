using Academy.Models.Models;

namespace Academy.Model.Dto.User
{
    public class UserResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public byte[] Image { get; set; }
        public int UserType { get; set; }
        public int UserContextId { get; set; }
        public int CompanyId { get; set; }
        public string PasswordText { get; set; }
    }
}
