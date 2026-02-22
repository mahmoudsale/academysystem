using Academy.Model.Dto.City;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class CityRepository : ICityRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public CityRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // or the current user id
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_City, parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<CityResponseDto>>> GetAll(CitySearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            //parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);

            var items = (await _unitOfWork.GetManyAsync<CityResponseDto>(SP_Names.Sp_City, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<CityResponseDto>>(items, totalCount);
        }

        //public async Task<RepositoryResponse<List<CityTimeZone>>> GetAllCityTimeZone()
        //{
        //    DynamicParameters parameters = new DynamicParameters();
        //    parameters.Add("Mode", SP_Modes.GetAllTimeZone);
        //    string sql = parameters.ToExecString(SP_Names.Sp_City);
        //    var items = (await _unitOfWork.GetManyAsync<CityTimeZone>(SP_Names.Sp_City, parameters)).ToList();

        //    return new RepositoryResponse<List<CityTimeZone>>(items, items.Count);
        //}

        public async Task<RepositoryResponse<List<CityTimeZone>>> GetAllCityTimeZone()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllTimeZone);

            // Execute the stored procedure
            var result = await _unitOfWork.GetManyAsync<CityTimeZone>(SP_Names.Sp_City, parameters);

            // Ensure we have a list even if null
            var items = result?.ToList() ?? new List<CityTimeZone>();

            return new RepositoryResponse<List<CityTimeZone>>(items, items.Count);
        }

        public async Task<CityDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<CityDto>(SP_Names.Sp_City, parameters);
            return result;
        }

        public async Task<CityResponseDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<CityResponseDto>(SP_Names.Sp_City, parameters);
            return result;
        }

        public async Task<CityDto> Insert(CityDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);

            parameters.Add("CityName", dto.CityName);
            parameters.Add("CityTimeZoneId", dto.CityTimeZoneId);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_City, parameters);

            int insertedId = parameters.Get<int>("InsertedId");
            dto.Id = insertedId;

            return dto;
        }

        public async Task<CityDto> Update(CityDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Update);

            parameters.Add("Id", dto.Id);
            parameters.Add("CityName", dto.CityName);
            parameters.Add("CityTimeZoneId", dto.CityTimeZoneId);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);
            parameters.Add("IsTimeZoneChanged", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_City, parameters);

            bool IsTimeZoneChanged = parameters.Get<bool>("IsTimeZoneChanged");
            dto.IsTimeZoneChanged = IsTimeZoneChanged;
            return dto;
        }

    }
}
