using Academy.Model;
using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;
using Academy.Services;
using Academy.Shared;
using Academy.Shared.Constant;

namespace Academy.MVC.NotificationManager
{
    public class NotificationManager : INotificationManager
    {
        private readonly IServiceWrapper _service;
        private readonly IEmailTemplateRenderer _templateRenderer;
        private readonly CommonLocalizationService localizationService;

        public NotificationManager(IServiceWrapper service, IEmailTemplateRenderer templateRenderer, CommonLocalizationService localizationService)
        {
            _service = service;
            _templateRenderer = templateRenderer;
            this.localizationService = localizationService;
        }

        public async Task SendAsync<T, W>(NotificationDto dto, T model, W whatsappModel, string lang = "English") where T : BaseNotification where W : BaseNotification
        {
            // Dynamically choose channel
            if (!string.IsNullOrEmpty(dto.RecipientUserId))
            {
                dto.Title = localizationService.GetLocalizedString(dto.Title, lang == Languages.English ? "en" : "ar-EG");
                // Create a reference to the base type
                BaseNotification baseModel = (BaseNotification)model;

                var siteSetting = GlobalSiteSettings.Settings;
                // Set shared academy-wide info
                baseModel.AcademyName = siteSetting.AcademyName;
                baseModel.AcademyEmail = siteSetting.AcademyEmail;
                baseModel.AcademyLogo = string.IsNullOrWhiteSpace(siteSetting.EmailLogo)
                                        ? siteSetting.AcademyLogo
                                        : siteSetting.EmailLogo;
                baseModel.AcademyPhone = siteSetting.AcademyPhoneNumber;
                baseModel.CurrentYear = DateTime.Now.ToString();

                //if (typeof(T) == typeof(SessionReport))
                //{
                //    var sessionReport = model as SessionReport;
                //    if (sessionReport != null && sessionReport.Attachments != null && sessionReport.Attachments.Count > 0)
                //    {
                //        sessionReport.Attachments.ForEach(x => x.FileLink = siteSetting.Data.CloudServiceBaseUrl + x.FileLink);
                //    }
                //}



                BaseNotification basewhatsappModel = (BaseNotification)whatsappModel;
                // Set shared academy-wide info
                basewhatsappModel.AcademyName = siteSetting.AcademyName;
                basewhatsappModel.AcademyEmail = siteSetting.AcademyEmail;
                basewhatsappModel.AcademyLogo = string.IsNullOrWhiteSpace(siteSetting.EmailLogo)
                                            ? siteSetting.AcademyLogo
                                            : siteSetting.EmailLogo;
                basewhatsappModel.AcademyPhone = siteSetting.AcademyPhoneNumber;
                basewhatsappModel.CurrentYear = DateTime.Now.Year.ToString();
                //if (typeof(W) == typeof(SessionReportWhatsApp))
                //{
                //    var whatsappModelObj = whatsappModel as SessionReportWhatsApp;
                //    if (whatsappModelObj != null && sessionReport.Attachments != null && sessionReport.Attachments.Count > 0)
                //    {
                //        sessionReport.Attachments.ForEach(x => x.FileLink = siteSetting.Data.CloudServiceBaseUrl + x.FileLink);
                //    }
                //}

                dto.EmailMessage = await _templateRenderer.RenderAsync(dto.TemplateName + ".cshtml", model, lang);
                if (whatsappModel != null)
                {
                    dto.WhatsAppMessage = await _templateRenderer.RenderWhatsappMessageAsync(dto.TemplateName + ".txt", whatsappModel, lang);
                }
            }


            await _service.NotificationService.Insert(dto);
        }

    }

}
