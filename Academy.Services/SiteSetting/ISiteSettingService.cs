using Academy.Model.Dto.SiteSetting;
using Academy.Shared.GenericResponse;

namespace Academy.Services.SiteSetting
{
    public interface ISiteSettingService
    {
        Task<ServiceResponse<SiteSettingDto>> Update(SiteSettingDto dto);
        Task<ServiceResponse<SiteSettingDto>> Get();
    }
}
