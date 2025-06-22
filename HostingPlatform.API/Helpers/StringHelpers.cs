using System.Text.RegularExpressions;

namespace HostingPlatform.API.Helpers
{
    public static class StringHelpers
    {
        private static readonly Regex _slugRx = new("[^a-z0-9-]", RegexOptions.Compiled);

        public static string ToSlug(string raw)
        {
            var slug = raw.Trim().ToLowerInvariant()
                          .Replace('ñ', 'n')           // caracteres básicos
                          .Replace('á', 'a').Replace('é', 'e')
                          .Replace('í', 'i').Replace('ó', 'o')
                          .Replace('ú', 'u');

            slug = _slugRx.Replace(slug, "-");        // sólo a-z 0-9 y guión
            slug = Regex.Replace(slug, "-{2,}", "-"); // guiones seguidos → uno
            return slug.Trim('-');
        }
    }
}
