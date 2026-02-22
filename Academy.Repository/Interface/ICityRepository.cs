using Academy.Model.Dto.City;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ICityRepository
    {
        Task<CityDto> Insert(CityDto dto);
        Task<CityDto> Update(CityDto dto);
        Task<CityDto> GetById(int Id);
        Task<CityResponseDto> FindById(int Id);
        Task<RepositoryResponse<List<CityResponseDto>>> GetAll(CitySearchDto dto);
        Task<int> Delete(int Id);
        Task<RepositoryResponse<List<CityTimeZone>>> GetAllCityTimeZone();
    }
}
