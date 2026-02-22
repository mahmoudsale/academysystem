using Academy.Model.Dto.Document;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class DocumentCategoryRepository : IDocumentCategoryRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public DocumentCategoryRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // or use the current user id
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_DocumentCategory, parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<DocumentCategoryResponseDto>>> GetAll(DocumentCategorySearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetAll);

            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);

            var items = (await _unitOfWork.GetManyAsync<DocumentCategoryResponseDto>(
                SP_Names.Sp_DocumentCategory, parameters)).ToList();

            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<DocumentCategoryResponseDto>>(items, totalCount);
        }

        public async Task<DocumentCategoryResponseDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<DocumentCategoryResponseDto>(
                SP_Names.Sp_DocumentCategory, parameters);

            return result;
        }

        public async Task<DocumentCategoryDto> Insert(DocumentCategoryDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_DocumentCategory, parameters);

            int insertedId = parameters.Get<int>("InsertedId");
            dto.Id = insertedId;

            return dto;
        }

        public async Task<DocumentCategoryDto> Update(DocumentCategoryDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Update);
            parameters.Add("Id", dto.Id);
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_DocumentCategory, parameters);

            return dto;
        }

    }
}
