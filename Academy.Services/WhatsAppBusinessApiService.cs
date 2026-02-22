using Academy.Model.Dto.SiteSetting;
using Academy.Repository.Interface;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Academy.Services
{
    public class WhatsAppBusinessApiService
    {
        private readonly HttpClient _httpClient;
        private readonly WhatsAppTokenManager _tokenManager;
        private readonly IRepositoryWrapper repository;

        public WhatsAppBusinessApiService(
            HttpClient httpClient,
            WhatsAppTokenManager tokenManager,
            IRepositoryWrapper repository)
        {
            _httpClient = httpClient;
            _tokenManager = tokenManager;
            this.repository = repository;
        }

        public async Task<WhatsAppMessageResponse> SendMessageAsync(string toPhoneNumber, string message)
        {
            try
            {
                var siteSettings = await repository.SiteSettingRepository.Get();

                if (string.IsNullOrEmpty(siteSettings.WhatsAppPhoneNumberId))
                {
                    throw new InvalidOperationException("WhatsApp Phone Number ID is not configured");
                }

                // Get valid access token
                var accessToken = await _tokenManager.GetValidAccessTokenAsync(siteSettings);
                if (string.IsNullOrEmpty(accessToken))
                {
                    throw new InvalidOperationException("Unable to obtain valid WhatsApp access token");
                }

                var apiVersion = siteSettings.WhatsAppApiVersion ?? "v18.0";
                var url = $"https://graph.facebook.com/{apiVersion}/{siteSettings.WhatsAppPhoneNumberId}/messages";

                // Clean phone number (remove + and ensure it starts with country code)
                var cleanPhoneNumber = CleanPhoneNumber(toPhoneNumber);

                var requestBody = new
                {
                    messaging_product = "whatsapp",
                    to = cleanPhoneNumber,
                    type = "text",
                    text = new
                    {
                        body = message
                    }
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Set authorization header with managed token
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);


                var response = await _httpClient.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();


                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = JsonSerializer.Deserialize<WhatsAppMessageResponse>(responseContent);
                    apiResponse.Success = response.IsSuccessStatusCode;
                    return apiResponse ?? new WhatsAppMessageResponse
                    {
                        Success = false,
                        Error = "Failed to parse response"
                    };
                }
                else
                {
                    var errorResponse = JsonSerializer.Deserialize<WhatsAppMessageResponse>(responseContent);
                    return new WhatsAppMessageResponse
                    {
                        Success = false,
                        Error = errorResponse?.Error ?? $"HTTP {response.StatusCode}: {responseContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                return new WhatsAppMessageResponse
                {
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        /// <summary>
        /// Check if a phone number is valid for WhatsApp
        /// </summary>
        public async Task<WhatsAppNumberCheckResponse> CheckNumberAsync(string phoneNumber, SiteSettingDto siteSettings)
        {
            try
            {
                if (string.IsNullOrEmpty(siteSettings.WhatsAppPhoneNumberId))
                {
                    throw new InvalidOperationException("WhatsApp Phone Number ID is not configured");
                }

                // Get valid access token
                var accessToken = await _tokenManager.GetValidAccessTokenAsync(siteSettings);
                if (string.IsNullOrEmpty(accessToken))
                {
                    throw new InvalidOperationException("Unable to obtain valid WhatsApp access token");
                }

                var apiVersion = siteSettings.WhatsAppApiVersion ?? "v18.0";
                var url = $"https://graph.facebook.com/{apiVersion}/{siteSettings.WhatsAppPhoneNumberId}/contacts";

                var cleanPhoneNumber = CleanPhoneNumber(phoneNumber);

                var requestBody = new
                {
                    contacts = new[]
                    {
                        new { wa_id = cleanPhoneNumber }
                    }
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<WhatsAppContactsResponse>(responseContent);
                    if (result?.Contacts?.Any() == true)
                    {
                        var contact = result.Contacts.First();
                        return new WhatsAppNumberCheckResponse
                        {
                            IsValid = true,
                            WaId = contact.WaId,
                            Input = contact.Input
                        };
                    }
                }

                return new WhatsAppNumberCheckResponse { IsValid = false };
            }
            catch (Exception ex)
            {
                return new WhatsAppNumberCheckResponse { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// Clean and format phone number for WhatsApp API
        /// </summary>


        private string CleanPhoneNumber(string phoneNumber, string defaultCountryCode = "966")
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return phoneNumber;

            // Remove all non-numeric characters except '+'
            var cleaned = new string(phoneNumber.Where(c => char.IsDigit(c) || c == '+').ToArray());

            // Convert "00" international prefix to "+"
            if (cleaned.StartsWith("00"))
                cleaned = "+" + cleaned.Substring(2);

            // If already starts with + and has at least country code length, return as is
            if (cleaned.StartsWith("+"))
                return cleaned;

            // If it starts with a 0 (local format) — remove it and add default country code
            if (cleaned.StartsWith("0"))
                return $"+{defaultCountryCode}{cleaned.Substring(1)}";

            // If number doesn’t start with + or 0 (e.g., “512345678”), assume it’s a local mobile number
            if (cleaned.Length >= 8 && !cleaned.StartsWith("+"))
                return $"+{defaultCountryCode}{cleaned}";

            // Otherwise, return cleaned version
            return cleaned;
        }




    }

    // Response Models
    public class WhatsAppApiResponse
    {
        public bool Success { get; set; }
        public string? MessageId { get; set; }
        public string? Error { get; set; }
    }

    public class WhatsAppErrorResponse
    {
        public WhatsAppError? Error { get; set; }
    }

    public class WhatsAppError
    {
        public string? Message { get; set; }
        public string? Type { get; set; }
        public int Code { get; set; }
    }

    public class WhatsAppNumberCheckResponse
    {
        public bool IsValid { get; set; }
        public string? WaId { get; set; }
        public string? Input { get; set; }
        public string? Error { get; set; }
    }

    public class WhatsAppContactsResponse
    {
        public List<WhatsAppContact>? Contacts { get; set; }
    }

    public class WhatsAppContact
    {
        public string? WaId { get; set; }
        public string? Input { get; set; }
    }

    public class WhatsAppMessageResponse
    {
        [JsonPropertyName("messaging_product")]
        public string MessagingProduct { get; set; }

        [JsonPropertyName("contacts")]
        public List<Contact> Contacts { get; set; }

        [JsonPropertyName("messages")]
        public List<Message> Messages { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }

    public class Contact
    {
        [JsonPropertyName("input")]
        public string Input { get; set; }

        [JsonPropertyName("wa_id")]
        public string WaId { get; set; }
    }

    public class Message
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
    }
}