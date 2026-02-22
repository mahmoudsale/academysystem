namespace Academy.Shared
{
    using Microsoft.Extensions.Localization;
    using System;
    using System.Globalization;
    using System.Reflection;

    public class CommonLocalizationService
    {
        private readonly IStringLocalizer _siteLocalizer;

        public CommonLocalizationService(IStringLocalizerFactory factory, string siteName = "Albayan")
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            var assemblyName = new AssemblyName(typeof(SiteResource).GetTypeInfo().Assembly.FullName);
            _siteLocalizer = factory.Create(nameof(SiteResource), assemblyName.Name);
        }

        /// <summary>
        /// Gets a localized string using the current UI culture.
        /// </summary>
        public string GetLocalizedString(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return key;

            var resource = _siteLocalizer[key];
            var localized = !resource.ResourceNotFound ? resource.Value : key;
            return localized;
            //return ReplaceBrandNames(localized);
        }

        /// <summary>
        /// Gets a localized string for a specific language code (e.g. "en", "ar").
        /// </summary>
        public string GetLocalizedString(string key, string lang)
        {
            if (string.IsNullOrWhiteSpace(key))
                return key;

            var originalCulture = CultureInfo.CurrentUICulture;

            try
            {
                CultureInfo.CurrentUICulture = new CultureInfo(lang);

                var resource = _siteLocalizer[key];
                var localized = !resource.ResourceNotFound ? resource.Value : key;
                return localized;
                //return ReplaceBrandNames(localized);
            }
            catch
            {
                return key;
            }
            finally
            {
                CultureInfo.CurrentUICulture = originalCulture;
            }
        }

        /// <summary>
        /// Gets whether the current UI culture is Arabic.
        /// </summary>
        public bool IsArabic => CultureInfo.CurrentUICulture.Name.StartsWith("ar", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Replaces legacy or old brand names with updated ones.
        /// </summary>
        private static string ReplaceBrandNames(string text)
        {
            return text
                .Replace("اقرأ", "أفواه القرآن", StringComparison.OrdinalIgnoreCase)
                .Replace("iqra", "AFWAH AL QURAN", StringComparison.OrdinalIgnoreCase)
                .Replace("Al Bayan", "AFWAH AL QURAN", StringComparison.OrdinalIgnoreCase)
                .Replace("البيان", "أفواه القرآن", StringComparison.OrdinalIgnoreCase);
        }
    }

}
