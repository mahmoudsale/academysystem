using Academy.Models.Models;
using Academy.Repository.Interface;
using System.Linq.Expressions;

namespace Academy.Repository.Implementation
{
    public class TestmonialRepository : ITestmonialRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public TestmonialRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public void CreateEntity(Testmonial testmonial)
        {
            throw new NotImplementedException();
        }

        public void DeleteEntity(Testmonial testmonial)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Testmonial> FindByExpression(Expression<Func<Testmonial, bool>> filterExpression)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Testmonial>> ListAsync()
        {
            throw new NotImplementedException();
        }

        public void UpdateEntity(Testmonial testmonial)
        {
            throw new NotImplementedException();
        }
    }
}
