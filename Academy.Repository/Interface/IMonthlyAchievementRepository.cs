using Academy.Model.Dto.MonthlyAchievement;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IMonthlyAchievementRepository
    {
        Task<MonthlyAchievementDto> Insert(MonthlyAchievementDto dto);
        Task<MonthlyAchievementDto> Update(MonthlyAchievementDto dto);
        Task<MonthlyAchievementDto> GetById(int Id);
        Task<RepositoryResponse<List<MonthlyAchievementResponseDto>>> GetAll(MonthlyAchievementSearchDto dto);
        Task<int> Delete(int Id);
    }
}
