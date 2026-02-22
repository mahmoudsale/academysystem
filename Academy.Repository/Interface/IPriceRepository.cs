
using Academy.Model.Dto.City;
using Academy.Model.Dto.Price;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{

    public interface IPriceRepository
    {


        Task<PriceDto> Insert(PriceDto dto);
        Task<PriceDto> Update(PriceDto dto);
        Task<PriceDto> GetById(int Id);
        Task<PriceDto> FindById(int Id);
        Task<RepositoryResponse<List<PriceResponseDto>>> GetAll(CitySearchDto dto);
        Task<int> Delete(int Id);

    }
}
