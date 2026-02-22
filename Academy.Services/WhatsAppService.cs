using Academy.Model.Dto.WhatsApp;
using Academy.Repository.Interface;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Academy.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly IRepositoryWrapper _repository;
        private readonly HttpClient _httpClient;
        private readonly string _apiToken; // From config
        private readonly string _apiUrl; // From config

        public WhatsAppService(IRepositoryWrapper repository, HttpClient httpClient)
        {
            _repository = repository;
            _httpClient = httpClient;
            // TODO: Get from configuration
            _apiToken = "your_whatsapp_api_token";
            _apiUrl = "https://api.whatsapp.com/v1/messages";
        }

        // Send outgoing message: Admin → WhatsApp API → User
        public async Task<WhatsAppMessageDto> SendMessage(string phoneNumber, string messageText, int? fromUserId = null)
        {
            // 1. Save message to database first
            var messageDto = new WhatsAppMessageDto
            {
                ConversationId = GetConversationId(phoneNumber), // Generate or get existing
                FromUserId = fromUserId,
                PhoneNumber = phoneNumber,
                MessageText = messageText,
                Direction = "OUT",
                SendDate = DateTime.UtcNow,
                IsRead = true, // Outgoing messages are read by sender
                MessageStatus = "Sent"
            };

            var savedMessage = await _repository.WhatsAppChatMessageRepository.Insert(messageDto);

            // 2. Send to WhatsApp API
            try
            {
                var payload = new
                {
                    to = phoneNumber,
                    type = "text",
                    text = new { body = messageText }
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiToken);

                var response = await _httpClient.PostAsync(_apiUrl, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var responseData = JsonSerializer.Deserialize<JsonElement>(responseContent);

                // Update with external message ID
                if (responseData.TryGetProperty("messages", out var messages) && messages.GetArrayLength() > 0)
                {
                    var externalId = messages[0].GetProperty("id").GetString();
                    await _repository.WhatsAppChatMessageRepository.UpdateStatus(externalId, "Sent");
                    savedMessage.ExternalMessageId = externalId;
                }
            }
            catch (Exception ex)
            {
                // Update status to failed
                await _repository.WhatsAppChatMessageRepository.UpdateStatus(savedMessage.ExternalMessageId, "Failed");
                // Log error
            }

            return savedMessage;
        }

        // Handle incoming message from webhook
        public async Task ReceiveIncomingMessage(string fromPhone, string messageText, string externalMessageId)
        {
            // 1. Save incoming message
            var messageDto = new WhatsAppMessageDto
            {
                ConversationId = GetConversationId(fromPhone),
                PhoneNumber = fromPhone,
                MessageText = messageText,
                Direction = "IN",
                SendDate = DateTime.UtcNow,
                IsRead = false,
                MessageStatus = "Delivered",
                ExternalMessageId = externalMessageId
            };

            await _repository.WhatsAppChatMessageRepository.Insert(messageDto);

            // 2. Broadcast to connected clients via SignalR
            // This will be called from the hub
        }

        // Update message status (from webhook)
        public async Task UpdateMessageStatus(string externalMessageId, string status)
        {
            await _repository.WhatsAppChatMessageRepository.UpdateStatus(externalMessageId, status);
        }

        // Helper to get or create conversation ID
        private int GetConversationId(string phoneNumber)
        {
            // For simplicity, use phone number hash or something
            // In real implementation, check if conversation exists or create new
            return phoneNumber.GetHashCode(); // Not ideal, but for demo
        }
    }

    public interface IWhatsAppService
    {
        Task<WhatsAppMessageDto> SendMessage(string phoneNumber, string messageText, int? fromUserId = null);
        Task ReceiveIncomingMessage(string fromPhone, string messageText, string externalMessageId);
        Task UpdateMessageStatus(string externalMessageId, string status);
    }
}