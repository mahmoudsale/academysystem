using Academy.Model.Dto.Currency;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Currency
{
    public class CurrencyService : ICurrencyService
    {
        private readonly IRepositoryWrapper repository;

        public CurrencyService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public async Task<ServiceResponse<int>> Delete(int id)
        {
            try
            {
                var result = await repository.CurrencyRepository.Delete(id);
                return new ServiceResponse<int>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<CurrencyDto>>> GetAll(CurrencySearchDto? dto)
        {
            try
            {
                var result = await repository.CurrencyRepository.GetAll(dto);
                return new ServiceResponse<List<CurrencyDto>>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<CurrencyDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CurrencyDto>> GetById(int id)
        {
            try
            {
                var result = await repository.CurrencyRepository.GetById(id);
                return new ServiceResponse<CurrencyDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CurrencyDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CurrencyDto>> Insert(CurrencyDto dto)
        {
            try
            {
                var result = await repository.CurrencyRepository.Insert(dto);
                return new ServiceResponse<CurrencyDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CurrencyDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CurrencyDto>> Update(CurrencyDto dto)
        {
            try
            {
                var result = await repository.CurrencyRepository.Update(dto);
                return new ServiceResponse<CurrencyDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CurrencyDto>(ex.GetExceptionsDetails());
            }
        }
    }

}
