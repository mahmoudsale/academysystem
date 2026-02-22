using Academy.Model.Dto.Message;
using Academy.Repository.Interface;

namespace Academy.Repository.Implementation
{
    public class EmailMessageRepository : IEmailMessageRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public EmailMessageRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public void CreateEmail(EmailMessageDto Email)
        {
            throw new NotImplementedException();
        }

        public void DeleteEmail(EmailMessageDto Email)
        {
            throw new NotImplementedException();
        }

        public Task<EmailMessageDto> FindByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EmailMessageDto>> ListAsync()
        {
            throw new NotImplementedException();
        }
    }
}
