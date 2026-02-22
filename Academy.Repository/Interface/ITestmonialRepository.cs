using Academy.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Repository.Interface
{
   public interface ITestmonialRepository
    {
        Task<IEnumerable<Testmonial>> ListAsync(); 

        void CreateEntity(Testmonial testmonial);
        void UpdateEntity(Testmonial testmonial);
        IQueryable<Testmonial> FindByExpression(Expression<Func<Testmonial, bool>> filterExpression);
        void DeleteEntity(Testmonial testmonial);
    }
}
