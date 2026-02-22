using Academy.Model.Dto.Student;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public StudentRepository(IGenericDapperRepository genericConnectionFactory)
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

            await _unitOfWork.ExecuteActionAsync("sp_Student", parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<StudentResponseDto>>> GetAll(StudentSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("FamilyId", dto.FamilyId);

            var items = (await _unitOfWork.GetManyAsync<StudentResponseDto>("sp_Student", parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<StudentResponseDto>>(items, totalCount);
        }

        public async Task<StudentDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETBYID");
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<StudentDto>("sp_Student", parameters);
            return result;
        }

        public async Task<StudentBalance> GetCurrentBalance(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GetCurrentBalance");
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString("sp_Student");
            var result = await _unitOfWork.GetAsync<StudentBalance>("sp_Student", parameters);
            return result;
        }

        public async Task<StudentResponseDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<StudentResponseDto>(SP_Names.Sp_Student, parameters);
            return result;
        }

        public async Task<StudentDto> Insert(StudentDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "INSERT");

            parameters.Add("Code", dto.Code);
            parameters.Add("FullName", dto.FullName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Phone", dto.Phone);
            parameters.Add("FamilyId", dto.FamilyId);
            parameters.Add("StudentHourAmount", dto.StudentHourAmount);
            parameters.Add("CityId", dto.CityId);
            parameters.Add("CurrencyId", dto.CurrencyId);
            parameters.Add("Url", dto.Url);
            parameters.Add("SecondEmail", dto.SecondEmail);
            parameters.Add("ThirdEmail", dto.ThirdEmail);
            parameters.Add("SecondPhone", dto.SecondPhone);
            parameters.Add("WalletNumber", dto.WalletNumber);
            parameters.Add("SecondWalletNumber", dto.SecondWalletNumber);
            parameters.Add("PaypalEmail", dto.paypalEmail);
            parameters.Add("PaypalEmailName", dto.paypalEmailName);
            parameters.Add("SecondPaypalEmail", dto.SecondpaypalEmail);
            parameters.Add("SecondPaypalEmailName", dto.SecondpaypalEmailName);
            parameters.Add("ReciveWhatsAppMessages", dto.ReciveWhatsAppMessages);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("Language", dto.Language);

            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync("sp_Student", parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<StudentDto> Update(StudentDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "UPDATE");

            parameters.Add("Id", dto.Id);
            parameters.Add("Code", dto.Code);
            parameters.Add("FullName", dto.FullName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Phone", dto.Phone);
            parameters.Add("StudentHourAmount", dto.StudentHourAmount);
            parameters.Add("CityId", dto.CityId);
            parameters.Add("CurrencyId", dto.CurrencyId);
            parameters.Add("Url", dto.Url);
            parameters.Add("FamilyId", dto.FamilyId);
            parameters.Add("SecondEmail", dto.SecondEmail);
            parameters.Add("ThirdEmail", dto.ThirdEmail);
            parameters.Add("SecondPhone", dto.SecondPhone);
            parameters.Add("WalletNumber", dto.WalletNumber);
            parameters.Add("SecondWalletNumber", dto.SecondWalletNumber);
            parameters.Add("PaypalEmail", dto.paypalEmail);
            parameters.Add("PaypalEmailName", dto.paypalEmailName);
            parameters.Add("SecondPaypalEmail", dto.SecondpaypalEmail);
            parameters.Add("SecondPaypalEmailName", dto.SecondpaypalEmailName);
            parameters.Add("ReciveWhatsAppMessages", dto.ReciveWhatsAppMessages);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);
            parameters.Add("Language", dto.Language);
            parameters.Add("IsCityChanged", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("OldCityTimeZone", dbType: DbType.String, size: 10, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Student, parameters);
            bool IsCityChanged = parameters.Get<bool>("IsCityChanged");
            string? OldCityTimeZone = parameters.Get<string>("OldCityTimeZone");

            dto.IsCityChanged = IsCityChanged;
            dto.OldCityTimeZone = parameters.Get<string>("OldCityTimeZone"); // assign to DTO
            return dto;
        }

        public async Task<StudentBalance> ModifyBalance(StudentBalance dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.ModifyStudentBalance);

            parameters.Add("Id", dto.StudentId);
            parameters.Add("NewBalance", dto.Amount);


            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString("sp_Student");
            await _unitOfWork.ExecuteActionAsync("sp_Student", parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }
    }
}
