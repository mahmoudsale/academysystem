using Academy.Model.Dto.Currency;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Currency
{
    public interface ICurrencyRepository
    {
        Task<CurrencyDto> Insert(CurrencyDto dto);
        Task<CurrencyDto> Update(CurrencyDto dto);
        Task<CurrencyDto> GetById(int Id);
        Task<RepositoryResponse<List<CurrencyDto>>> GetAll(CurrencySearchDto dto);
        Task<int> Delete(int Id);
    }
}
