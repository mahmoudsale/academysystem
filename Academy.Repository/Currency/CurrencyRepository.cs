using Academy.Model.Dto.Currency;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Currency
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public CurrencyRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "DELETE");
            parameters.Add("Id", id);
            parameters.Add("ModifiedBy", 1); // Replace with current user id if needed
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync("sp_Currency", parameters);
            return id;
        }

        public async Task<RepositoryResponse<List<CurrencyDto>>> GetAll(CurrencySearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETALL");
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);

            var items = (await _unitOfWork.GetManyAsync<CurrencyDto>("sp_Currency", parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<CurrencyDto>>(items, totalCount);
        }

        public async Task<CurrencyDto> GetById(int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETBYID");
            parameters.Add("Id", id);

            var result = await _unitOfWork.GetAsync<CurrencyDto>("sp_Currency", parameters);
            return result;
        }

        public async Task<CurrencyDto> Insert(CurrencyDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "INSERT");
            parameters.Add("Name", dto.Name);
            parameters.Add("Rate", dto.Rate);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync("sp_Currency", parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<CurrencyDto> Update(CurrencyDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "UPDATE");
            parameters.Add("Id", dto.Id);
            parameters.Add("Name", dto.Name);
            parameters.Add("Rate", dto.Rate);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync("sp_Currency", parameters);
            return dto;
        }
    }

}
