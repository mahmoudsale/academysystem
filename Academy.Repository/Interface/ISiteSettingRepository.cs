using Academy.Model.Dto.SiteSetting;

namespace Academy.Repository.Interface
{
    public interface ISiteSettingRepository
    {

        Task<SiteSettingDto> Update(SiteSettingDto dto);
        Task<SiteSettingDto> Get();
    }
}
