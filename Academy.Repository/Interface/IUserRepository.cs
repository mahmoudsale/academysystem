using Academy.Model.Dto.User;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IUserRepository
    {
        Task<UserDto> Insert(UserDto dto);
        Task<UserDto> Update(UserDto dto);
        Task<UserDto> GetById(int Id);
        Task<RepositoryResponse<List<UserResponseDto>>> GetAll(UserSearchDto dto);
        Task<int> Delete(int Id);
        Task<UserResponseDto> FindById(int Id);
        Task<UserResponseDto> Login(UserLoginDto dto);
        Task<UserResponseDto> FindByUserName(string UserName);
        Task<PasswordResetTokenDto> SavePasswordResetToken(PasswordResetTokenDto dto);
        Task<PasswordResetTokenDto> GetValidPasswordResetToken(string token, string email);
    }

}
