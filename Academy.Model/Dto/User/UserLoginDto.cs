using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.User
{
    public class UserLoginDto
    {
        [Required(ErrorMessageResourceName = "EmailIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Email", ResourceType = typeof(ModelResources))]
        public string Email { get; set; }

        [Required(ErrorMessageResourceName = "PasswordIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Password", ResourceType = typeof(ModelResources))]
        public string Password { get; set; }

        [Display(Name = "Rememberme", ResourceType = typeof(ModelResources))]
        public bool RememberMe { get; set; }
    }
}
