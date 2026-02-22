namespace Academy.MVC.NotificationManager
{
    public interface IEmailTemplateRenderer
    {
        Task<string> RenderAsync<T>(string templateName, T model, string lang = "English");
        Task<string> RenderWhatsappMessageAsync<T>(string templateName, T model, string lang = "English");

    }
}
