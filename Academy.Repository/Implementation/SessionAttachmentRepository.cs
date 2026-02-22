using Academy.Models.Models;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class SessionAttachmentRepository : ISessionAttachmentRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public SessionAttachmentRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_SessionAttachments, parameters);

            return Id;
        }

        public async Task<SessionAttachment> GetById(int Id)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);
            var result = await _unitOfWork.GetAsync<SessionAttachment>(SP_Names.sp_SessionAttachments, parameters);
            return result;
        }

        public async Task<RepositoryResponse<List<SessionAttachment>>> GetBySessionId(int Id)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("SessionId", Id);

            // Define output parameter for total count (if your SP provides it)
            //parameters.Add("TotalCount", dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Output);

            var items = (await _unitOfWork.GetManyAsync<SessionAttachment>(SP_Names.sp_SessionAttachments, parameters)).ToList();

            //int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<SessionAttachment>>(items, items.Count);
        }


        public async Task<SessionAttachment> Insert(SessionAttachment dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Insert);

            parameters.Add("SessionId", dto.SessionId);
            parameters.Add("FileLink", dto.FileLink);
            parameters.Add("FileName", dto.FileName);

            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("IsDeleted", 0);

            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_SessionAttachments, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public Task<SessionAttachment> Update(SessionAttachment dto)
        {
            throw new NotImplementedException();
        }
    }
}
