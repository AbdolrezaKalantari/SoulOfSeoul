using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace SoulOfSeoul.WebApp.Helpers
{
    public static partial class BioRenderer
    {
        private static readonly Regex LinkRegex = new(
            @"\[([^\[\]]{1,200})\]\((https?://[^\s)]+|/(?!/)[^\s)]*)\)",
            RegexOptions.Compiled);

        public static string Render(string? bio)
        {
            if (string.IsNullOrWhiteSpace(bio)) return string.Empty;

            var sb = new StringBuilder();
            var last = 0;

            foreach (Match m in LinkRegex.Matches(bio))
            {
                sb.Append(WebUtility.HtmlEncode(bio[last..m.Index]));

                var text = WebUtility.HtmlEncode(m.Groups[1].Value);
                var url = m.Groups[2].Value;
                var isInternal = url.StartsWith('/');
                var attrs = isInternal ? "" : " target=\"_blank\" rel=\"noopener nofollow\"";

                sb.Append($"<a href=\"{WebUtility.HtmlEncode(url)}\"{attrs}>{text}</a>");
                last = m.Index + m.Length;
            }

            sb.Append(WebUtility.HtmlEncode(bio[last..]));
            return sb.ToString().Replace("\r\n", "\n").Replace("\n", "<br />");
        }
    }
}
