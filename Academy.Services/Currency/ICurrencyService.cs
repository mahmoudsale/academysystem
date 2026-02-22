using Academy.Model.Dto.Currency;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Currency
{
    public interface ICurrencyService
    {
        Task<ServiceResponse<CurrencyDto>> Insert(CurrencyDto dto);
        Task<ServiceResponse<CurrencyDto>> GetById(int id);
        Task<ServiceResponse<List<CurrencyDto>>> GetAll(CurrencySearchDto? dto);
        Task<ServiceResponse<CurrencyDto>> Update(CurrencyDto dto);
        Task<ServiceResponse<int>> Delete(int id);
    }
}
