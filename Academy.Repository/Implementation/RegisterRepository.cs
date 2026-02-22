using Academy.Model.Dto.EvaluationSession;
using Academy.Model.Dto.Registeration;
using Academy.Models.Models;
using Academy.Repository.Interface;

namespace Academy.Repository.Implementation
{
    public class RegisterRepository : IRegisterRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public RegisterRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public Task<RegisterDto> FindByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public void FreeEvaluationSession(FreeEvaluationSessionDto freeEvaluationSession)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<RegisterDto>> ListAsync()
        {
            throw new NotImplementedException();
        }

        public void NewsLetterSubscribe(NewsLetterSubscriber newsLetterSubscriber)
        {
            throw new NotImplementedException();
        }

        public void Register(RegisterDto register)
        {
            throw new NotImplementedException();
        }

        public void UpdateRegister(RegisterDto register)
        {
            throw new NotImplementedException();
        }
    }
}
