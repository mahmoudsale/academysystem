using Academy.Model.Dto.WhatsApp;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class WhatsAppChatMessageRepository : IWhatsAppChatMessageRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public WhatsAppChatMessageRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<WhatsAppMessageDto> Insert(WhatsAppMessageDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);
            parameters.Add("ConversationId", dto.ConversationId);
            parameters.Add("FromUserId", dto.FromUserId);
            parameters.Add("ToUserId", dto.ToUserId);
            parameters.Add("PhoneNumber", dto.PhoneNumber);
            parameters.Add("ToPhoneNumber", dto.ToPhoneNumber);
            parameters.Add("MessageText", dto.MessageText);
            parameters.Add("Direction", dto.Direction);
            parameters.Add("SendDate", dto.SendDate);
            parameters.Add("IsRead", dto.IsRead);
            parameters.Add("MessageStatus", dto.MessageStatus);
            parameters.Add("ExternalMessageId", dto.ExternalMessageId);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.Sp_WhatsAppMessages);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_WhatsAppMessages, parameters);

            int insertedId = parameters.Get<int>("InsertedId");
            dto.Id = insertedId;

            return dto;
        }

        public async Task<RepositoryResponse<List<WhatsAppConversationDto>>> GetConversations()
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", "GET_CONVERSATIONS");

            var items = (await _unitOfWork.GetManyAsync<WhatsAppConversationDto>(SP_Names.Sp_WhatsAppMessages, parameters)).ToList();

            return new RepositoryResponse<List<WhatsAppConversationDto>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<WhatsAppMessageDto>>> GetMessages(int conversationId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", "GET_MESSAGES");
            parameters.Add("ConversationId", conversationId);

            var items = (await _unitOfWork.GetManyAsync<WhatsAppMessageDto>(SP_Names.Sp_WhatsAppMessages, parameters)).ToList();

            return new RepositoryResponse<List<WhatsAppMessageDto>>(items, items.Count);
        }

        public async Task MarkAsRead(int conversationId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", "MARK_AS_READ");
            parameters.Add("ConversationId", conversationId);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_WhatsAppMessages, parameters);
        }

        public async Task UpdateStatus(string externalMessageId, string status)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", "UPDATE_STATUS");
            parameters.Add("ExternalMessageId", externalMessageId);
            parameters.Add("MessageStatus", status);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_WhatsAppMessages, parameters);
        }
    }
}