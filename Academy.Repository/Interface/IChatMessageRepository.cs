using Academy.Model.Dto.Message;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IChatMessageRepository
    {
        Task<ChatMessageDto> Insert(ChatMessageDto dto);
        Task<ChatMessageDto> Update(ChatMessageDto dto);
        Task<ChatMessageDto> GetById(int Id);
        Task<ChatMessageResponseDto> FindById(int Id);
        Task<RepositoryResponse<List<ChatMessageResponseDto>>> GetAll(ChatMessageSearchDto dto);
        Task<RepositoryResponse<List<ChatConversationDto>>> GetConversations(int currentUserId);
        Task<int> Delete(int Id);
    }



}
