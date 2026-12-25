using System;

namespace AiProjects
{
    /// <summary>
    /// The address of the Qdrant server. Stored in the project's SQLite file
    /// (table LlmGeneralSettings, key QdrantUrl). Nothing saved = http://localhost:6333,
    /// which is what the program always used.
    /// </summary>
    public static class QdrantSettings
    {
        public const string DefaultUrl = "http://localhost:6333";

        private const string Key = "QdrantUrl";

        /// <summary>Returns the cleaned address, or null (and a Persian message) when it is invalid.</summary>
        public static string TryNormalize(string url, out string error)
        {
            error = null;

            string value = (url ?? string.Empty).Trim();

            if (value.Length == 0)
                return DefaultUrl;

            if (value.IndexOf("://", StringComparison.Ordinal) < 0)
                value = "http://" + value;

            Uri uri;

            if (!Uri.TryCreate(value, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                error = "آدرس معتبر نیست. نمونه: http://localhost:6333";
                return null;
            }

            return value.TrimEnd('/');
        }

        /// <summary>The saved address; any problem (no database, bad value) gives the default.</summary>
        public static string LoadUrl()
        {
            try
            {
                string saved = LlmSettings.GetGeneralSetting(Key, null);

                if (string.IsNullOrWhiteSpace(saved))
                    return DefaultUrl;

                string error;
                string normalized = TryNormalize(saved, out error);

                return normalized ?? DefaultUrl;
            }
            catch (Exception)
            {
                return DefaultUrl;
            }
        }

        public static void SaveUrl(string url)
        {
            LlmSettings.SetGeneralSetting(Key, url);
        }
    }
}
