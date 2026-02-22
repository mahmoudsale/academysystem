using Academy.Model.Dto.Family;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IFamilyRepository
    {

        Task<FamilyDto> Insert(FamilyDto dto);
        Task<FamilyDto> Update(FamilyDto dto);
        Task<FamilyDto> GetById(int Id);
        Task<FamilyResponseDto> FindById(int Id);

        Task<RepositoryResponse<List<FamilyResponseDto>>> GetAll(FamilySearchDto dto);
        Task<int> Delete(int Id);
    }
}