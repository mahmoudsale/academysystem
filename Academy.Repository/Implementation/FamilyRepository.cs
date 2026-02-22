using Academy.Model.Dto.Family;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class FamilyRepository : IFamilyRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public FamilyRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", "DELETE");
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // or use current user id
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync("sp_Family", parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<FamilyResponseDto>>> GetAll(FamilySearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            string sql = parameters.ToExecString("sp_Family");
            var items = (await _unitOfWork.GetManyAsync<FamilyResponseDto>("sp_Family", parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<FamilyResponseDto>>(items, totalCount);
        }

        public async Task<FamilyDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETBYID");
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<FamilyDto>("sp_Family", parameters);
            return result;
        }

        public async Task<FamilyResponseDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<FamilyResponseDto>("sp_Family", parameters);
            return result;
        }

        public async Task<FamilyDto> Insert(FamilyDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "INSERT");

            parameters.Add("FullName", dto.FullName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Phone", dto.Phone);
            parameters.Add("SecondEmail", dto.SecondEmail);
            parameters.Add("ThirdEmail", dto.ThirdEmail);
            parameters.Add("SecondPhone", dto.SecondPhone);
            parameters.Add("WalletNumber", dto.WalletNumber);
            parameters.Add("SecondWalletNumber", dto.SecondWalletNumber);
            parameters.Add("paypalEmail", dto.paypalEmail);
            parameters.Add("paypalEmailName", dto.paypalEmailName);
            parameters.Add("SecondpaypalEmail", dto.SecondpaypalEmail);
            parameters.Add("SecondpaypalEmailName", dto.SecondpaypalEmailName);
            parameters.Add("ReciveWhatsAppMessages", dto.ReciveWhatsAppMessages);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("Language", dto.Language);

            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync("sp_Family", parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<FamilyDto> Update(FamilyDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "UPDATE");

            parameters.Add("Id", dto.Id);
            parameters.Add("FullName", dto.FullName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Phone", dto.Phone);
            parameters.Add("SecondEmail", dto.SecondEmail);
            parameters.Add("ThirdEmail", dto.ThirdEmail);
            parameters.Add("SecondPhone", dto.SecondPhone);
            parameters.Add("WalletNumber", dto.WalletNumber);
            parameters.Add("SecondWalletNumber", dto.SecondWalletNumber);
            parameters.Add("paypalEmail", dto.paypalEmail);
            parameters.Add("paypalEmailName", dto.paypalEmailName);
            parameters.Add("SecondpaypalEmail", dto.SecondpaypalEmail);
            parameters.Add("SecondpaypalEmailName", dto.SecondpaypalEmailName);
            parameters.Add("ReciveWhatsAppMessages", dto.ReciveWhatsAppMessages);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);
            parameters.Add("Language", dto.Language);

            await _unitOfWork.ExecuteActionAsync("sp_Family", parameters);
            return dto;
        }
    }
}