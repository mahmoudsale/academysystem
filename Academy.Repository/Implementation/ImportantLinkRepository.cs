using Academy.Models.Models;
using Academy.Repository.Interface;
using System.Linq.Expressions;

namespace Academy.Repository.Implementation
{
    public class ImportantLinkRepository : IimportantLinkRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public ImportantLinkRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public void CreateLink(ImportantLink importantLink)
        {
            throw new NotImplementedException();
        }

        public void DeleteLink(ImportantLink importantLink)
        {
            throw new NotImplementedException();
        }

        public Task<ImportantLink> FindByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ImportantLink>> ListLinksAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ImportantLink>> ListLinksAsync(Expression<Func<ImportantLink, bool>> expression = null)
        {
            throw new NotImplementedException();
        }

        public void UpdateLink(ImportantLink importantLink)
        {
            throw new NotImplementedException();
        }
    }
}
