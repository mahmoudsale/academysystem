using Academy.Model.Dto.Course;
using Academy.Repository.Interface;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class CourseRepository : ICourseRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public CourseRepository(IGenericDapperRepository genericConnectionFactory)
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

            await _unitOfWork.ExecuteActionAsync("sp_Course", parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<CourseResponseDto>>> GetAll(CourseSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETALL");
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            //parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);

            var items = (await _unitOfWork.GetManyAsync<CourseResponseDto>("sp_Course", parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<CourseResponseDto>>(items, totalCount);
        }

        public async Task<CourseDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETBYID");
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<CourseDto>("sp_Course", parameters);
            return result;
        }

        public async Task<CourseDto> Insert(CourseDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "INSERT");
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("DescriptionAr", dto.DescriptionAr);
            parameters.Add("DescriptionEng", dto.DescriptionEng);
            parameters.Add("ImageUrl", dto.FileName);
            parameters.Add("FileName", dto.FileName);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync("sp_Course", parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<CourseDto> Update(CourseDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "UPDATE");
            parameters.Add("Id", dto.Id);
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("DescriptionAr", dto.DescriptionAr);
            parameters.Add("DescriptionEng", dto.DescriptionEng);
            parameters.Add("ImageUrl", dto.FileName);
            parameters.Add("FileName", dto.FileName);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync("sp_Course", parameters);

            return dto;
        }

    }
}


