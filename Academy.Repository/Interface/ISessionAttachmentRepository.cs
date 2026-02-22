using Academy.Models.Models;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ISessionAttachmentRepository
    {
        Task<SessionAttachment> Insert(SessionAttachment dto);
        Task<SessionAttachment> Update(SessionAttachment dto);
        Task<SessionAttachment> GetById(int Id);
        Task<RepositoryResponse<List<SessionAttachment>>> GetBySessionId(int Id);
        Task<int> Delete(int Id);

    }
}
