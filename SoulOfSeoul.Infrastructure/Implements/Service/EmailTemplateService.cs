using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.Infrastructure.Implements.Service
{
    internal class EmailTemplateService : IEmailTemplateService
    {
        private readonly string _emailTemplate;
        public EmailTemplateService()
        {
            _emailTemplate = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "EmailTemplates");
        }
        public async Task<string> RenderTemplateAsync(string templateName, IDictionary<string, string> replacements)
        {
            var filePath = Path.Combine(_emailTemplate, $"{templateName}.html");
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Email template '{templateName}.html' not found at {filePath}");
            }
            var templateContent = await File.ReadAllTextAsync(filePath);

            foreach (var item in replacements)
            {
                templateContent = templateContent.Replace($"{{{{{item.Key}}}}}", item.Value);
            }
            return templateContent;
        }
    }
}
