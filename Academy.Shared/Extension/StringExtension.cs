namespace Academy.Shared.Extension
{
    public static class StringExtension
    {
        public static string ToS3Key(this string url)
        {
            if (string.IsNullOrEmpty(url))
                return string.Empty;

            try
            {
                var uri = new Uri(url);
                // Remove the leading slash
                return uri.AbsolutePath.TrimStart('/');
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
