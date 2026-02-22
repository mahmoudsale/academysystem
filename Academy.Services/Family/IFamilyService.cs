using Academy.Model.Dto.Family;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Family
{
    public interface IFamilyService
    {
        Task<ServiceResponse<FamilyDto>> Insert(FamilyDto dto);
        Task<ServiceResponse<FamilyDto>> GetById(int Id);
        Task<ServiceResponse<FamilyResponseDto>> FindById(int Id);

        Task<ServiceResponse<List<FamilyResponseDto>>> GetAll(FamilySearchDto? dto);
        Task<ServiceResponse<FamilyDto>> Update(FamilyDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
    }
}