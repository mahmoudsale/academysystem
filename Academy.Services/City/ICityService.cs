using Academy.Model.Dto.City;
using Academy.Shared.GenericResponse;

namespace Academy.Services.City
{
    public interface ICityService
    {
        Task<ServiceResponse<CityDto>> Insert(CityDto dto);
        Task<ServiceResponse<CityDto>> GetById(int Id);
        Task<ServiceResponse<List<CityResponseDto>>> GetAll(CitySearchDto? dto);
        Task<ServiceResponse<CityDto>> Update(CityDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
        Task<ServiceResponse<List<CityTimeZone>>> GetAllCityTimeZone();
    }
}
