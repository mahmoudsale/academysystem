using Academy.Model.Dto.Message;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class WhatsappMessageRepository : IWhatsappMessageRepository
    {

        private readonly IGenericDapperRepository _unitOfWork;

        public WhatsappMessageRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            var query = "DELETE FROM WhatsappMessages WHERE Id = @Id";
            await _unitOfWork.ExecuteActionAsync(query, new { Id });
            return 1;
        }

        public async Task<RepositoryResponse<List<WhatsappMessageResponseDto>>> GetAll(WhatsappMessageSearchDto dto)
        {
            var query = @"SELECT Id, To, From, SendDate, SentMessage, TemplateName, Status, ResultObject, Type, IsRead
                         FROM WhatsappMessages
                         ORDER BY SendDate DESC";

            var result = await _unitOfWork.GetManyAsync<WhatsappMessageResponseDto>(query, commandType: System.Data.CommandType.Text);
            return new RepositoryResponse<List<WhatsappMessageResponseDto>>(result.ToList(), result.Count());
        }

        public async Task<WhatsappMessageResponseDto> GetById(int Id)
        {
            var query = @"SELECT Id, To, From, SendDate, SentMessage, TemplateName, Status, ResultObject, Type, IsRead
                         FROM WhatsappMessages
                         WHERE Id = @Id";

            return await _unitOfWork.GetAsync<WhatsappMessageResponseDto>(query, new { Id });
        }

        public async Task<WhatsappMessageDto> Insert(WhatsappMessageDto dto)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Mode", SP_Modes.Insert);

                parameters.Add("To", dto.To);
                parameters.Add("From", dto.From);
                parameters.Add("SendDate", dto.SendDate);
                parameters.Add("SentMessage", dto.SentMessage);
                parameters.Add("TemplateName", dto.TemplateName);
                parameters.Add("Status", dto.Status);
                parameters.Add("ResultObject", dto.ResultObject);
                parameters.Add("Type", dto.Type);
                parameters.Add("IsRead", dto.IsRead);

                parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                string sql = parameters.ToExecString(SP_Names.Sp_WhatsappMessage);
                await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_WhatsappMessage, parameters);

                dto.Id = parameters.Get<int>("InsertedId");
                return dto;
            }
            catch (Exception ex)
            {
                // If something goes wrong, log the error and store the error message in ResultObject
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Mode", SP_Modes.Insert);

                parameters.Add("To", dto.To);
                parameters.Add("From", dto.From);
                parameters.Add("SendDate", dto.SendDate);
                parameters.Add("SentMessage", dto.SentMessage);
                parameters.Add("TemplateName", dto.TemplateName);
                parameters.Add("Status", "Error");
                parameters.Add("ResultObject", ex.Message);
                parameters.Add("Type", dto.Type);
                parameters.Add("IsRead", dto.IsRead);

                parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                string sql = parameters.ToExecString(SP_Names.Sp_WhatsappMessage);
                await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_WhatsappMessage, parameters);

                dto.Id = parameters.Get<int>("InsertedId");
                return dto;
            }
        }


        public async Task<WhatsappMessageDto> Update(WhatsappMessageDto dto)
        {
            var query = @"UPDATE WhatsappMessages
                         SET To = @To, From = @From, SendDate = @SendDate, SentMessage = @SentMessage,
                             TemplateName = @TemplateName, Status = @Status, ResultObject = @ResultObject,
                             Type = @Type, IsRead = @IsRead
                         WHERE Id = @Id";

            await _unitOfWork.ExecuteActionAsync(query, dto, System.Data.CommandType.Text);
            return dto;
        }
    }
}
