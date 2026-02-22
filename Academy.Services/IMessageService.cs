using Academy.Model.Dto.SiteSetting;

namespace Academy.Services
{
    public interface IMessageService
    {
        Task<bool> SendEmailAsync(string recipientUserId, string title, string message, SiteSettingDto siteSettingDto);
        Task<bool> SendWhatsAppMessageAsync(string toPhoneNumber, string message, SiteSettingDto siteSettingDto);
    }
}
