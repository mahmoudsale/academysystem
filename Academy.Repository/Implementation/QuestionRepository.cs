using Academy.Models.Models;
using Academy.Repository.Interface;

namespace Academy.Repository.Implementation
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public QuestionRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public void CreateQuestion(Question course)
        {
            throw new NotImplementedException();
        }

        public void DeleteQuestion(Question course)
        {
            throw new NotImplementedException();
        }

        public Task<Question> FindByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Question>> ListAsync()
        {
            throw new NotImplementedException();
        }

        public void UpdateQuestion(Question dbEntity)
        {
            throw new NotImplementedException();
        }
    }
}
