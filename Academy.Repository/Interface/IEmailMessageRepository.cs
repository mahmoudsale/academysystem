using Academy.Model.Dto.Message;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Repository.Interface
{
    public  interface IEmailMessageRepository
    { 
        Task<IEnumerable<EmailMessageDto>> ListAsync(); 
        void CreateEmail(EmailMessageDto Email);
        void DeleteEmail(EmailMessageDto Email);
        Task<EmailMessageDto> FindByIdAsync(int Id);  
    }
}
