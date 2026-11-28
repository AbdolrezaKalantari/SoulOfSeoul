using System.Text.RegularExpressions;

namespace SoulOfSeoul.Application.Common
{
    public static class SlugHelper
    {
        public static string GenerateSlug(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var slug = text.Trim().ToLowerInvariant();
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"\s+", " ").Trim();
            slug = Regex.Replace(slug, @"\s", "-");
            return slug;
        }
    }
}
