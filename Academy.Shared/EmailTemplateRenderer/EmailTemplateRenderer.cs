using RazorLight;
using System.Text;

namespace Academy.Shared.EmailTemplateRenderer
{
    public class EmailTemplateRenderer
    {
        private RazorLightEngine _engine;

        public EmailTemplateRenderer()
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates");
            _engine = new RazorLightEngineBuilder()
                .UseFileSystemProject(fullPath)
                .UseMemoryCachingProvider()
                .Build();
        }

        public async Task<string> RenderAsync<T>(string templateName, T model)
        {

            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", templateName);
            string templateContent = File.ReadAllText(templatePath, Encoding.UTF8);
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "Templates");
            _engine = new RazorLightEngineBuilder()
                .UseFileSystemProject(fullPath)
                .UseMemoryCachingProvider()
                .Build();

            string result = await _engine.CompileRenderStringAsync("templateKey", templateContent, model);
            return result;
        }

        public string FixEncoding(string input, int sourceCodePage = 1256)
        {
            Encoding sourceEncoding = Encoding.GetEncoding(sourceCodePage);
            Encoding targetEncoding = Encoding.UTF8;

            byte[] sourceBytes = sourceEncoding.GetBytes(input);
            return targetEncoding.GetString(sourceBytes);
        }
    }
}
