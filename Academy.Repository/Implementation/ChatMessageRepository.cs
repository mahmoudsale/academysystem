using Academy.Model.Dto.Message;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class ChatMessageRepository : IChatMessageRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public ChatMessageRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<ChatMessageDto> Insert(ChatMessageDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);

            parameters.Add("FromUser", dto.FromUser);
            parameters.Add("ToUser", dto.ToUser);
            parameters.Add("MessageText", dto.MessageText);
            parameters.Add("SendDate", dto.SendDate);
            parameters.Add("IsRead", dto.IsRead);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_ChatMessage, parameters);

            int insertedId = parameters.Get<int>("InsertedId");
            dto.Id = insertedId;

            return dto;
        }

        public async Task<ChatMessageDto> Update(ChatMessageDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Update);

            parameters.Add("Id", dto.Id);
            parameters.Add("FromUser", dto.FromUser);
            parameters.Add("ToUser", dto.ToUser);
            parameters.Add("MessageText", dto.MessageText);
            parameters.Add("SendDate", dto.SendDate);
            parameters.Add("IsRead", dto.IsRead);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_ChatMessage, parameters);

            return dto;
        }

        public async Task<ChatMessageDto> GetById(int Id)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<ChatMessageDto>(SP_Names.Sp_ChatMessage, parameters);
            return result;
        }

        public async Task<ChatMessageResponseDto> FindById(int Id)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<ChatMessageResponseDto>(SP_Names.Sp_ChatMessage, parameters);
            return result;
        }

        public async Task<RepositoryResponse<List<ChatMessageResponseDto>>> GetAll(ChatMessageSearchDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("FromUser", dto.FromUser);
            parameters.Add("ToUser", dto.ToUser);
            parameters.Add("IsRead", dto.IsRead);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.Sp_ChatMessage);
            var items = (await _unitOfWork.GetManyAsync<ChatMessageResponseDto>(SP_Names.Sp_ChatMessage, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<ChatMessageResponseDto>>(items, totalCount);
        }

        public async Task<RepositoryResponse<List<ChatConversationDto>>> GetConversations(int currentUserId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetConversations);
            parameters.Add("CurrentUserId", currentUserId);

            var conversations = (await _unitOfWork.GetManyAsync<ChatConversationDto>(SP_Names.Sp_ChatMessage, parameters)).ToList();

            return new RepositoryResponse<List<ChatConversationDto>>(conversations, conversations.Count);
        }

        public async Task<int> Delete(int Id)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_ChatMessage, parameters);

            return Id;
        }
    }
}
