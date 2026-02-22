using Academy.Model.Dto.Family;
using Academy.Model.Dto.Session;
using Academy.Model.Dto.User;
using Academy.Repository.Interface;
using Academy.Shared;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Family
{
    public class FamilyService : IFamilyService
    {
        private readonly IRepositoryWrapper repository;
        private readonly S3Service s3Service;
        private readonly CommonLocalizationService myLocalizer;

        public FamilyService(IRepositoryWrapper repository, S3Service s3Service, CommonLocalizationService myLocalizer)
        {
            this.repository = repository;
            this.s3Service = s3Service;
            this.myLocalizer = myLocalizer;
        }
        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<List<FamilyResponseDto>>> GetAll(FamilySearchDto? dto)
        {
            try
            {
                var result = await repository.FamilyRepository.GetAll(dto);
                return new ServiceResponse<List<FamilyResponseDto>>(result.Data, result.TotalCount);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<FamilyResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<FamilyDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.FamilyRepository.GetById(Id);
                return new ServiceResponse<FamilyDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<FamilyDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<FamilyResponseDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.FamilyRepository.FindById(Id);
                return new ServiceResponse<FamilyResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<FamilyResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<FamilyDto>> Insert(FamilyDto dto)
        {
            try
            {
                var existUser = await repository.UserRepository.FindByUserName(dto.Email);
                if (existUser != null)
                {
                    return new ServiceResponse<FamilyDto>(myLocalizer.GetLocalizedString("EmailAlreadyExist"));
                }
                var result = await repository.FamilyRepository.Insert(dto);

                if (result != null && result.Id > 0)
                {
                    var user = new UserDto
                    {
                        FullName = dto.FullName,
                        Email = dto.Email,
                        Password = DefaultUserData.Password,
                        PasswordText = DefaultUserData.Password,
                        UserName = dto.Email,
                        UserType = (int)UserTypeEnum.Family,
                        UserContextId = dto.Id,
                        IsActive = true
                    };
                    var saveUserResult = await repository.UserRepository.Insert(user);
                }
                return new ServiceResponse<FamilyDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<FamilyDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<FamilyDto>> Update(FamilyDto dto)
        {
            try
            {
                var existUser = await repository.UserRepository.FindByUserName(dto.Email);
                if (existUser != null && existUser.UserContextId != dto.Id)
                {
                    return new ServiceResponse<FamilyDto>(myLocalizer.GetLocalizedString("EmailAlreadyExist"));
                }

                var result = await repository.FamilyRepository.Update(dto);
                return new ServiceResponse<FamilyDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<FamilyDto>(ex.GetExceptionsDetails());
            }
        }
    }
}