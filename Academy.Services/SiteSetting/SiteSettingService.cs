using Academy.Model;
using Academy.Model.Dto.SiteSetting;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.SiteSetting
{
    public class SiteSettingService : ISiteSettingService
    {
        private readonly IRepositoryWrapper repository;

        public SiteSettingService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public async Task<ServiceResponse<SiteSettingDto>> Get()
        {
            try
            {
                var result = await repository.SiteSettingRepository.Get();
                return new ServiceResponse<SiteSettingDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SiteSettingDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<SiteSettingDto>> Update(SiteSettingDto dto)
        {
            try
            {
                var result = await repository.SiteSettingRepository.Update(dto);
                GlobalSiteSettings.Settings = dto;
                return new ServiceResponse<SiteSettingDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SiteSettingDto>(ex.GetExceptionsDetails());
            }
        }
    }
}
