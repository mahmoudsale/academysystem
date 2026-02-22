using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

using Academy.Models.Models;
namespace Academy.Repository.Interface
{
    public interface IQuestionRepository
    {
        Task<IEnumerable<Question>> ListAsync();
        void CreateQuestion(Question course);
        void DeleteQuestion(Question course);
        Task<Question> FindByIdAsync(int Id);
        void UpdateQuestion(Question dbEntity);
    }
}
