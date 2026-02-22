using Academy.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Repository.Interface
{
   public interface IimportantLinkRepository
    {
        Task<IEnumerable<ImportantLink>> ListLinksAsync(); 
       Task<IEnumerable<ImportantLink>> ListLinksAsync(Expression<Func<ImportantLink, bool>> expression = null);

        void CreateLink(ImportantLink importantLink);
        void DeleteLink(ImportantLink importantLink);
        Task<ImportantLink> FindByIdAsync(int Id); 
        void UpdateLink(ImportantLink importantLink);
    }
}
