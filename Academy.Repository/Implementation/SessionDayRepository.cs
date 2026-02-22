using Academy.Models.Models;
using Academy.Repository.Interface;
using System.Linq.Expressions;

namespace Academy.Repository.Implementation
{
    public class SessionDayRepository : ISessionDayRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public SessionDayRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public void CreateSessionDay(SessionDay SessionDay)
        {
            throw new NotImplementedException();
        }

        public void DeleteSessionDay(SessionDay SessionDay)
        {
            throw new NotImplementedException();
        }

        public Task<SessionDay> FindSessionDayById(int Id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<SessionDay> ListAsync(Expression<Func<SessionDay, bool>> filterExpression)
        {
            throw new NotImplementedException();
        }

        public Task<List<SessionDay>> ListAsync(int MasterId, bool tracking = false)
        {
            throw new NotImplementedException();
        }

        public void UpdateSessionDay(SessionDay SessionDay)
        {
            throw new NotImplementedException();
        }
    }
}
