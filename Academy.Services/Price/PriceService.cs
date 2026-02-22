using Academy.Model.Dto.Price;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Price
{
    public class PriceService : IPriceService
    {
        private readonly IRepositoryWrapper repository;

        public PriceService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            try
            {
                var result = await repository.PriceRepository.Delete(Id);
                return new ServiceResponse<int>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<PriceResponseDto>>> GetAll()
        {
            var result = await repository.PriceRepository.GetAll(null);
            return new ServiceResponse<List<PriceResponseDto>>(result.Data);
        }

        public async Task<ServiceResponse<PriceDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.PriceRepository.GetById(Id);
                return new ServiceResponse<PriceDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PriceDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PriceDto>> Insert(PriceDto dto)
        {
            try
            {
                var result = await repository.PriceRepository.Insert(dto);
                return new ServiceResponse<PriceDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PriceDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PriceDto>> Update(PriceDto dto)
        {
            try
            {
                var result = await repository.PriceRepository.Update(dto);
                return new ServiceResponse<PriceDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PriceDto>(ex.GetExceptionsDetails());
            }
        }
    }
}