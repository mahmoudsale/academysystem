using Academy.Model.Dto.WhatsApp;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IWhatsAppChatMessageRepository
    {
        Task<WhatsAppMessageDto> Insert(WhatsAppMessageDto dto);
        Task<RepositoryResponse<List<WhatsAppConversationDto>>> GetConversations();
        Task<RepositoryResponse<List<WhatsAppMessageDto>>> GetMessages(int conversationId);
        Task MarkAsRead(int conversationId);
        Task UpdateStatus(string externalMessageId, string status);
    }
}