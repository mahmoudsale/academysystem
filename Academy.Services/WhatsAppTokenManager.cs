using Academy.Model.Dto.SiteSetting;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace Academy.Services
{
    /// <summary>
    /// Manages WhatsApp API tokens and authentication
    /// </summary>
    public class WhatsAppTokenManager
    {
        private readonly IMemoryCache _cache;
        private readonly HttpClient _httpClient;
        private const string TokenCacheKey = "WhatsApp_AccessToken";
        private readonly TimeSpan TokenExpiration = TimeSpan.FromHours(23); // Refresh token before it expires

        public WhatsAppTokenManager(IMemoryCache cache, HttpClient httpClient)
        {
            _cache = cache;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Get a valid access token, refreshing if necessary
        /// </summary>
        public async Task<string?> GetValidAccessTokenAsync(SiteSettingDto siteSettings)
        {
            // Try to get from cache first
            if (_cache.TryGetValue(TokenCacheKey, out string? cachedToken))
            {
                return cachedToken;
            }

            // If no cached token or it's expired, get a new one
            //var newToken = await RefreshAccessTokenAsync(siteSettings);

            var newToken = await RefreshAccessTokenAsync(siteSettings);

            if (!string.IsNullOrEmpty(newToken))
            {
                _cache.Set(TokenCacheKey, newToken, TokenExpiration);
            }

            return newToken;
        }

        /// <summary>
        /// Refresh the access token using the permanent token
        /// </summary>
        private async Task<string?> RefreshAccessTokenAsync(SiteSettingDto siteSettings)
        {
            try
            {
                if (string.IsNullOrEmpty(siteSettings.WhatsAppAccessToken))
                {
                    throw new InvalidOperationException("WhatsApp permanent token is not configured");
                }

                // For WhatsApp Business API, the access token is usually permanent
                // and doesn't need refreshing. This method is here for future extensibility
                // if you need to implement token refresh logic.

                // For now, just return the configured token
                return siteSettings.WhatsAppAccessToken;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing WhatsApp token: {ex.Message}");
                return null;
            }
        }

        public async Task<string> RefreshLongLivedTokenAsync(string shortLivedToken)
        {
            try
            {
                string _appId = "254620017489296";
                string _appSecret = "6e90835c6dba723a7080cd322bc5b51f";

                // Use v18.0 and URL-encode the token
                var url = $"https://graph.facebook.com/v18.0/oauth/access_token" +
                          $"?grant_type=fb_exchange_token" +
                          $"&client_id={_appId}" +
                          $"&client_secret={_appSecret}" +
                          $"&fb_exchange_token={Uri.EscapeDataString(shortLivedToken)}";

                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Error refreshing token: {response.StatusCode}, {content}");

                using var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;

                if (root.TryGetProperty("access_token", out var tokenElement))
                    return tokenElement.GetString();

                throw new Exception("access_token not found in response: " + content);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to refresh WhatsApp token: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Validate if the current token is still valid
        /// </summary>
        public async Task<bool> ValidateTokenAsync(SiteSettingDto siteSettings)
        {
            try
            {
                var token = await GetValidAccessTokenAsync(siteSettings);
                if (string.IsNullOrEmpty(token))
                    return false;

                // Test the token by making a simple API call
                var apiVersion = siteSettings.WhatsAppApiVersion ?? "v18.0";
                var url = $"https://graph.facebook.com/{apiVersion}/me";

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Clear the cached token (useful when token is updated)
        /// </summary>
        public void ClearCachedToken()
        {
            _cache.Remove(TokenCacheKey);
        }
    }
}