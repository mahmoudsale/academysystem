using Academy.Model.Dto.Post;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class PostRepository : IPostRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public PostRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", "DELETE");
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // or current user id
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Posts, parameters);

            return Id;
        }




        public async Task<RepositoryResponse<List<PostResponseDto>>> GetAll(PostSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETALL");
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("CategoryId", dto.CategoryId);
            string sql = parameters.ToExecString(SP_Names.sp_Posts);
            var items = (await _unitOfWork.GetManyAsync<PostResponseDto>(SP_Names.sp_Posts, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<PostResponseDto>>(items, totalCount);
        }

        public async Task<RepositoryResponse<List<PostCategory>>> GetPostCategories()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETPOSTCATEGORIES");

            string sql = parameters.ToExecString(SP_Names.sp_Posts);
            var items = (await _unitOfWork.GetManyAsync<PostCategory>(SP_Names.sp_Posts, parameters)).ToList();


            return new RepositoryResponse<List<PostCategory>>(items, items.Count);
        }
        public async Task<PostDto> GetById(int Id)
        {

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETBYID");
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.sp_Posts);
            var result = await _unitOfWork.GetAsync<PostDto>(SP_Names.sp_Posts, parameters);
            return result;
        }

        public async Task<PostResponseDto> FindById(int Id)
        {

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "FINDBYID");
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.sp_Posts);
            var result = await _unitOfWork.GetAsync<PostResponseDto>(SP_Names.sp_Posts, parameters);
            return result;
        }

        public async Task<PostDto> Insert(PostDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "INSERT");
            parameters.Add("HeaderAr", dto.HeaderAr);
            parameters.Add("HeaderEng", dto.HeaderEng);
            parameters.Add("ContentAr", dto.ContentAr);
            parameters.Add("ContentEng", dto.ContentEng);
            parameters.Add("DescriptionAr", dto.DescriptionAr);
            parameters.Add("DescriptionEng", dto.DescriptionEng);
            parameters.Add("CategoryId", dto.CategoryId);
            parameters.Add("Image", dto.ImagePath);
            parameters.Add("Status", dto.Status);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.sp_Posts);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Posts, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<PostDto> Update(PostDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "UPDATE");
            parameters.Add("Id", dto.Id);
            parameters.Add("HeaderAr", dto.HeaderAr);
            parameters.Add("HeaderEng", dto.HeaderEng);
            parameters.Add("ContentAr", dto.ContentAr);
            parameters.Add("ContentEng", dto.ContentEng);
            parameters.Add("DescriptionAr", dto.DescriptionAr);
            parameters.Add("DescriptionEng", dto.DescriptionEng);
            parameters.Add("CategoryId", dto.CategoryId);
            parameters.Add("Image", dto.ImagePath);
            parameters.Add("Status", dto.Status);
            parameters.Add("UpdatedBy", dto.LastUpdatedBy);
            parameters.Add("UpdatedDate", dto.UpdatedDate);
            string sql = parameters.ToExecString(SP_Names.sp_Posts);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Posts, parameters);

            return dto;
        }

    }
}
