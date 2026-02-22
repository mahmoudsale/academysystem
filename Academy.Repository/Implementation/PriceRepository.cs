using Academy.Model.Dto.City;
using Academy.Model.Dto.Price;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{

    public class PriceRepository : IPriceRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public PriceRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", "DELETE");
            parameters.Add("Id", Id);
            parameters.Add("UpdatedBy", 1); // or current user id
            //parameters.Add("UpdatedDate", DateTime.Now);
            string sql = parameters.ToExecString(SP_Names.Sp_Price);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Price, parameters);

            return Id;
        }

        public async Task<PriceDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETBYID");
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<PriceDto>(SP_Names.Sp_Price, parameters);
            return result;
        }


        public async Task<RepositoryResponse<List<PriceResponseDto>>> GetAll(CitySearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETALL");
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            var result = await _unitOfWork.GetManyAsync<PriceResponseDto>(SP_Names.Sp_Price, parameters);

            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<PriceResponseDto>>(result.ToList(), totalCount);
        }

        public async Task<PriceDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETBYID");
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<PriceDto>(SP_Names.Sp_Price, parameters);
            return result;
        }

        public async Task<PriceDto> Insert(PriceDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "INSERT");
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("PriceNote", dto.PriceNote);
            parameters.Add("MinutesCategory", (int)dto.MinutesCategory); // enum to int
            parameters.Add("NumberOfClassPerMonth", dto.NumberOfClassPerMonth);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.Sp_Price);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Price, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }


        public async Task<PriceDto> Update(PriceDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "UPDATE");
            parameters.Add("Id", dto.Id);
            parameters.Add("TitleAr", dto.TitleAr);
            parameters.Add("TitleEng", dto.TitleEng);
            parameters.Add("PriceNote", dto.PriceNote);
            parameters.Add("MinutesCategory", (int)dto.MinutesCategory); // enum to int
            parameters.Add("NumberOfClassPerMonth", dto.NumberOfClassPerMonth);
            parameters.Add("UpdatedBy", dto.LastUpdatedBy);
            parameters.Add("UpdatedDate", dto.UpdatedDate);
            string sql = parameters.ToExecString(SP_Names.Sp_Price);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Price, parameters);

            return dto;
        }

    }
}
