using Academy.Model.Dto.User;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.User
{
    public class UserService : IUserService
    {
        private readonly IRepositoryWrapper repository;

        public UserService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public Task<ServiceResponse<UserResponseDto>> FindById(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<UserResponseDto>> FindByUserName(string UserName)
        {
            try
            {
                var result = await repository.UserRepository.FindByUserName(UserName);
                return new ServiceResponse<UserResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<UserResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<UserResponseDto>>> GetAll(UserSearchDto? dto)
        {
            try
            {
                var result = await repository.UserRepository.GetAll(dto);
                return new ServiceResponse<List<UserResponseDto>>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<UserResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public Task<ServiceResponse<UserDto>> GetById(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<UserDto>> Insert(UserDto dto)
        {
            try
            {
                var result = await repository.UserRepository.Insert(dto);
                return new ServiceResponse<UserDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<UserDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<UserResponseDto>> Login(UserLoginDto dto)
        {
            try
            {
                var result = await repository.UserRepository.Login(dto);
                return new ServiceResponse<UserResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<UserResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PasswordResetTokenDto>> SavePasswordResetToken(PasswordResetTokenDto dto)
        {
            try
            {
                var result = await repository.UserRepository.SavePasswordResetToken(dto);
                return new ServiceResponse<PasswordResetTokenDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PasswordResetTokenDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PasswordResetTokenDto>> GetValidPasswordResetToken(string token, string email)
        {
            try
            {
                var result = await repository.UserRepository.GetValidPasswordResetToken(token, email);
                return new ServiceResponse<PasswordResetTokenDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PasswordResetTokenDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<UserDto>> Update(UserDto dto)
        {
            try
            {
                var result = await repository.UserRepository.Update(dto);
                return new ServiceResponse<UserDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<UserDto>(ex.GetExceptionsDetails());
            }
        }
    }
}
