using Academy.Model.Dto.EvaluationSession;
using Academy.Model.Dto.Registeration;
using Academy.Models.Models;

namespace Academy.Repository.Interface
{
    public interface IRegisterRepository
    {
        Task<IEnumerable<RegisterDto>> ListAsync();
        void Register(RegisterDto register);
        Task<RegisterDto> FindByIdAsync(int Id);

        void UpdateRegister(RegisterDto register);
        void FreeEvaluationSession(FreeEvaluationSessionDto freeEvaluationSession);
        void NewsLetterSubscribe(NewsLetterSubscriber newsLetterSubscriber);

    }
}
