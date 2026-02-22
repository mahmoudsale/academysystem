using Academy.Model.Dto.MonthlyAchievement;
using Academy.Shared.GenericResponse;

namespace Academy.Services.MonthlyAchivement
{
    public interface IMonthlyAchivementService
    {
        Task<ServiceResponse<MonthlyAchievementDto>> Insert(MonthlyAchievementDto dto);
        Task<ServiceResponse<MonthlyAchievementDto>> GetById(int Id);
        Task<ServiceResponse<List<MonthlyAchievementResponseDto>>> GetAll(MonthlyAchievementSearchDto? dto);
        Task<ServiceResponse<MonthlyAchievementDto>> Update(MonthlyAchievementDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
    }
}
