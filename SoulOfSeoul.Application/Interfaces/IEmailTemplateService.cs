namespace SoulOfSeoul.Application.Interfaces
{
    public interface IEmailTemplateService
    {
        Task<string> RenderTemplateAsync(string templateName, IDictionary<string, string> replacements);
    }
}
