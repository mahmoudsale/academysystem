using RazorLight;
using System.Text;

namespace Academy.MVC.NotificationManager
{
    public class EmailTemplateRenderer : IEmailTemplateRenderer
    {
        private readonly RazorLightEngine _engine;
        private readonly IWebHostEnvironment env;
        public string EmailTemplatesPath { get; set; }
        public EmailTemplateRenderer(IWebHostEnvironment env)
        {
            //var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates");
            this.env = env;
            EmailTemplatesPath = Path.Combine(env.ContentRootPath, "EmailTemplates");
            _engine = new RazorLightEngineBuilder()
                .UseFileSystemProject(EmailTemplatesPath)
                .UseMemoryCachingProvider()
                .Build();





        }

        public async Task<string> RenderAsync<T>(string templateName, T model, string lang = "English")
        {
            try
            {
                string path = Path.Combine(EmailTemplatesPath, lang, templateName);

                //string path = Path.Combine("EmailTemplates", lang, templateName);
                string templateContent = await File.ReadAllTextAsync(path);
                return await _engine.CompileRenderStringAsync("templateKey", templateContent, model);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        public async Task<string> RenderWhatsappMessageAsync<T>(string templateName, T model, string lang = "English")
        {
            try
            {
                string path = Path.Combine("WhatsAppTemplates", lang, templateName);
                var template = File.ReadAllText(path, Encoding.UTF8);

                // Convert model to dictionary
                var parameters = model.GetType()
                                      .GetProperties()
                                      .ToDictionary(
                                          p => p.Name,
                                          p => p.GetValue(model)?.ToString() ?? string.Empty
                                      );

                return ReplacePlaceholders(template, parameters);

            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        //private static string ReplacePlaceholders(string template, Dictionary<string, string> parameters)
        //{

        //    foreach (var param in parameters)
        //    {
        //        template = template.Replace($"{{{param.Key}}}", param.Value);
        //    }
        //    return template;
        //}
        private static string ReplacePlaceholders(string template, Dictionary<string, string> parameters)
        {
            foreach (var param in parameters)
            {
                string value = string.IsNullOrWhiteSpace(param.Value)
                    ? "—"
                    : param.Value;

                template = template.Replace($"{{{param.Key}}}", value);
            }

            return template;
        }

    }
}
