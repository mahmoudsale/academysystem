using Academy.Model.Dto.Notification;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public NotificationRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // replace with current user id
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Notification, parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<NotificationDto>>> GetAll(NotificationSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("IsSent", dto.IsSent);

            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.Sp_Notification);
            var items = (await _unitOfWork.GetManyAsync<NotificationDto>(SP_Names.Sp_Notification, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<NotificationDto>>(items, totalCount);
        }

        public async Task<NotificationResponseDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<NotificationResponseDto>(SP_Names.Sp_Notification, parameters);
            return result;
        }

        public async Task<NotificationDto> Insert(NotificationDto dto)
        {
            try
            {

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Mode", SP_Modes.Insert);

                parameters.Add("Title", dto.Title);
                parameters.Add("RecipientUserId", dto.RecipientUserId);
                parameters.Add("RecipientUserPhone", dto.RecipientUserPhone);
                parameters.Add("TemplateName", dto.TemplateName);
                parameters.Add("EmailMessage", dto.EmailMessage, DbType.String);
                parameters.Add("WhatsAppMessage", dto.WhatsAppMessage);
                parameters.Add("SmsMessage", dto.SmsMessage);
                parameters.Add("IsSent", dto.IsSent);
                parameters.Add("Link", dto.Link);
                parameters.Add("SentDate", dto.SentDate);
                parameters.Add("CreatedBy", dto.CreatedBy);
                parameters.Add("CreatedDate", dto.CreatedDate ?? DateTime.Now);
                parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                string sql = parameters.ToExecString(SP_Names.Sp_Notification);
                await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Notification, parameters);

                dto.Id = parameters.Get<int>("InsertedId");
                return dto;
            }
            catch (Exception ex)
            {

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Mode", SP_Modes.Insert);

                parameters.Add("Title", dto.Title);
                parameters.Add("RecipientUserId", dto.RecipientUserId);
                parameters.Add("TemplateName", dto.TemplateName);
                parameters.Add("EmailMessage", ex.Message);
                parameters.Add("WhatsAppMessage", dto.WhatsAppMessage);
                parameters.Add("SmsMessage", dto.SmsMessage);
                parameters.Add("IsSent", dto.IsSent);
                parameters.Add("Link", dto.Link);
                parameters.Add("SentDate", dto.SentDate);
                parameters.Add("CreatedBy", dto.CreatedBy);
                parameters.Add("CreatedDate", dto.CreatedDate ?? DateTime.Now);
                parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                string sql = parameters.ToExecString(SP_Names.Sp_Notification);
                await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Notification, parameters);

                dto.Id = parameters.Get<int>("InsertedId");
                return dto;
            }
        }

        public async Task<NotificationDto> Update(NotificationDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Update);

            parameters.Add("Id", dto.Id);
            parameters.Add("Title", dto.Title);
            parameters.Add("RecipientUserId", dto.RecipientUserId);
            parameters.Add("TemplateName", dto.TemplateName);
            parameters.Add("EmailMessage", dto.EmailMessage);
            parameters.Add("WhatsAppMessage", dto.WhatsAppMessage);
            parameters.Add("SmsMessage", dto.SmsMessage);
            parameters.Add("IsSent", dto.IsSent);
            parameters.Add("IsWhatsAppSent", dto.IsWhatsAppSent);
            parameters.Add("Link", dto.Link);
            parameters.Add("SentDate", dto.SentDate);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate ?? DateTime.Now);
            string sql = parameters.ToExecString(SP_Names.Sp_Notification);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Notification, parameters);

            return dto;
        }
    }
}
