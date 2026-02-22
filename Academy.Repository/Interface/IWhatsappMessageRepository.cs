using Academy.Model.Dto.Message;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IWhatsappMessageRepository
    {
        Task<WhatsappMessageDto> Insert(WhatsappMessageDto dto);
        Task<WhatsappMessageDto> Update(WhatsappMessageDto dto);
        Task<WhatsappMessageResponseDto> GetById(int Id);
        Task<RepositoryResponse<List<WhatsappMessageResponseDto>>> GetAll(WhatsappMessageSearchDto dto);
        Task<int> Delete(int Id);

    }
}
