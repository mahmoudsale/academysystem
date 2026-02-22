using Academy.Model.Dto.User;
using Academy.Shared.GenericResponse;

namespace Academy.Services.User
{
    public interface IUserService
    {
        Task<ServiceResponse<UserDto>> Insert(UserDto dto);

        Task<ServiceResponse<UserDto>> GetById(int Id);
        Task<ServiceResponse<UserResponseDto>> FindById(int Id);
        Task<ServiceResponse<UserResponseDto>> FindByUserName(string UserName);

        Task<ServiceResponse<List<UserResponseDto>>> GetAll(UserSearchDto? dto);
        Task<ServiceResponse<UserDto>> Update(UserDto dto);
        Task<ServiceResponse<UserResponseDto>> Login(UserLoginDto dto);

        Task<ServiceResponse<PasswordResetTokenDto>> SavePasswordResetToken(PasswordResetTokenDto dto);
        Task<ServiceResponse<PasswordResetTokenDto>> GetValidPasswordResetToken(string token, string email);

    }
}
