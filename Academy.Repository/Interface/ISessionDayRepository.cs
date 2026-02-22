using Academy.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Repository.Interface
{
  public  interface ISessionDayRepository
    { 
        IQueryable<SessionDay> ListAsync(Expression<Func<SessionDay, bool>> filterExpression);
        Task<SessionDay> FindSessionDayById(int Id);
        Task<List<SessionDay>> ListAsync(int MasterId, bool tracking = false);
        void CreateSessionDay(SessionDay SessionDay);
        void UpdateSessionDay(SessionDay SessionDay);
        void DeleteSessionDay(SessionDay SessionDay);
         
    }
}
