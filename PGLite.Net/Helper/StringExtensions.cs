namespace PGLite.Net.Helper
{
    public static class StringExtensions
    {

        public static string ToPascalCase(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var words = value
                .Split(new[] { ' ', '_', '-', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(w => char.ToUpperInvariant(w[0]) + (w.Length > 1 ? w.Substring(1).ToLowerInvariant() : string.Empty));

            return string
                .Join("", words);
        }

    }
}
