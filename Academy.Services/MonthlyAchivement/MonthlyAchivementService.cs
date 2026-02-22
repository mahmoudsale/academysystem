using Academy.Model.Dto.MonthlyAchievement;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.MonthlyAchivement
{
    public class MonthlyAchivementService : IMonthlyAchivementService
    {
        private readonly IRepositoryWrapper repository;

        public MonthlyAchivementService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }
        public Task<ServiceResponse<int>> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<List<MonthlyAchievementResponseDto>>> GetAll(MonthlyAchievementSearchDto? dto)
        {
            try
            {
                var result = await repository.MonthlyAchievementRepository.GetAll(dto);
                return new ServiceResponse<List<MonthlyAchievementResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<MonthlyAchievementResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<MonthlyAchievementDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.MonthlyAchievementRepository.GetById(Id);
                return new ServiceResponse<MonthlyAchievementDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<MonthlyAchievementDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<MonthlyAchievementDto>> Insert(MonthlyAchievementDto dto)
        {
            try
            {
                var result = await repository.MonthlyAchievementRepository.Insert(dto);
                return new ServiceResponse<MonthlyAchievementDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<MonthlyAchievementDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<MonthlyAchievementDto>> Update(MonthlyAchievementDto dto)
        {
            try
            {
                var result = await repository.MonthlyAchievementRepository.Update(dto);
                return new ServiceResponse<MonthlyAchievementDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<MonthlyAchievementDto>(ex.GetExceptionsDetails());
            }
        }
    }
}
