using Academy.Model.Dto.Price;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Price
{
    public interface IPriceService
    {
        Task<ServiceResponse<List<PriceResponseDto>>> GetAll();
        Task<ServiceResponse<PriceDto>> Insert(PriceDto dto);
        Task<ServiceResponse<PriceDto>> GetById(int Id);
        Task<ServiceResponse<PriceDto>> Update(PriceDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
    }
}