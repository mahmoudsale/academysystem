using Academy.Model.Dto.Document;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public DocumentRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // replace with current user id if needed
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Document, parameters);
            return Id;
        }

        public async Task<RepositoryResponse<List<DocumentResponseDto>>> GetAll(DocumentSearchDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);

            var items = (await _unitOfWork.GetManyAsync<DocumentResponseDto>(
                SP_Names.Sp_Document, parameters)).ToList();

            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<DocumentResponseDto>>(items, totalCount);
        }

        public async Task<DocumentResponseDto> GetById(int Id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<DocumentResponseDto>(SP_Names.Sp_Document, parameters);
            return result;
        }

        public async Task<DocumentDto> Insert(DocumentDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Insert);
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("DescriptionAr", dto.DescriptionAr);
            parameters.Add("DescriptionEng", dto.DescriptionEng);
            parameters.Add("FileName", dto.FileName.FileName);
            parameters.Add("DocumentCategoryId", dto.DocumentCategoryId);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Document, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<DocumentDto> Update(DocumentDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Update);
            parameters.Add("Id", dto.Id);
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("DescriptionAr", dto.DescriptionAr);
            parameters.Add("DescriptionEng", dto.DescriptionEng);
            parameters.Add("FileName", dto.FileName.FileName);
            parameters.Add("DocumentCategoryId", dto.DocumentCategoryId);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Document, parameters);
            return dto;
        }

    }
}
