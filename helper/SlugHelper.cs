using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace BlogApp.helper
{
    public static class SlugHelper
    {
        private static readonly Regex NonSlugChars = new Regex(@"[^a-z0-9\u1780-\u17FF]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex MultiDash = new Regex(@"-+", RegexOptions.Compiled);

        public static string ToSlug(string input, int maxLength = 120)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            string normalized = input.Normalize(NormalizationForm.FormD);
            string hyphenated = NonSlugChars.Replace(normalized, "-");
            string cleaned = MultiDash.Replace(hyphenated, "-").Trim('-');
            if (cleaned.Length > maxLength)
                cleaned = cleaned.Substring(0, maxLength).Trim('-');
            return cleaned;
        }
    }
}
