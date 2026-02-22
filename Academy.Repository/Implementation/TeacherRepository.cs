using Academy.Model.Dto.Teacher;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public TeacherRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1);
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Teacher, parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<TeacherResponseDto>>> GetAll(TeacherSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            var items = (await _unitOfWork.GetManyAsync<TeacherResponseDto>(SP_Names.Sp_Teacher, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");
            return new RepositoryResponse<List<TeacherResponseDto>>(items, totalCount);
        }

        public async Task<TeacherDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.Sp_Teacher);
            var result = await _unitOfWork.GetAsync<TeacherDto>(SP_Names.Sp_Teacher, parameters);
            return result;
        }

        public async Task<TeacherResponseDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.Sp_Teacher);
            var result = await _unitOfWork.GetAsync<TeacherResponseDto>(SP_Names.Sp_Teacher, parameters);

            return result;
        }



        public async Task<TeacherDto> Insert(TeacherDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);

            parameters.Add("FullName", dto.FullName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Phone", dto.Phone);
            parameters.Add("Description", dto.Description);
            parameters.Add("CityId", dto.CityId);
            parameters.Add("ZoomEmail", dto.ZoomEmail);
            parameters.Add("ZoomPassword", dto.ZoomPassword);
            parameters.Add("Language", dto.Language);
            parameters.Add("CurrencyId", dto.CurrencyId);
            parameters.Add("ImageUrl", dto.Url);
            parameters.Add("TeacherHourAmount", dto.TeacherHourAmount);
            parameters.Add("ZoomLink", dto.ZoomLink);
            parameters.Add("AnotherEmail", dto.AnotherEmail);
            parameters.Add("AnotherPhone", dto.AnotherPhone);
            parameters.Add("WalletNumber", dto.WalletNumber);
            parameters.Add("AnotherWalletNumber", dto.AnotherWalletNumber);
            parameters.Add("RelativePhoneNumber", dto.RelativePhoneNumber);
            parameters.Add("AnotherRelativePhoneNumber", dto.AnotherRelativePhoneNumber);
            parameters.Add("ReciveWhatsAppMessages", dto.ReciveWhatsAppMessages);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Teacher, parameters);

            int insertedId = parameters.Get<int>("InsertedId");
            dto.Id = insertedId;

            return dto;
        }


        public async Task<TeacherDto> Update(TeacherDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Update);

            parameters.Add("Id", dto.Id);
            parameters.Add("FullName", dto.FullName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Phone", dto.Phone);
            parameters.Add("CityId", dto.CityId);
            parameters.Add("CurrencyId", dto.CurrencyId);
            parameters.Add("Description", dto.Description);
            parameters.Add("ImageUrl", dto.Url);
            parameters.Add("TeacherHourAmount", dto.TeacherHourAmount);
            parameters.Add("ZoomLink", dto.ZoomLink);
            parameters.Add("AnotherEmail", dto.AnotherEmail);
            parameters.Add("AnotherPhone", dto.AnotherPhone);
            parameters.Add("WalletNumber", dto.WalletNumber);
            parameters.Add("AnotherWalletNumber", dto.AnotherWalletNumber);
            parameters.Add("RelativePhoneNumber", dto.RelativePhoneNumber);
            parameters.Add("AnotherRelativePhoneNumber", dto.AnotherRelativePhoneNumber);
            parameters.Add("ReciveWhatsAppMessages", dto.ReciveWhatsAppMessages);

            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);
            parameters.Add("Language", dto.Language);
            parameters.Add("IsCityChanged", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("OldCityTimeZone", dbType: DbType.String, size: 10, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Teacher, parameters);
            bool IsCityChanged = parameters.Get<bool>("IsCityChanged");
            string? OldCityTimeZone = parameters.Get<string>("OldCityTimeZone");

            dto.IsCityChanged = IsCityChanged;
            dto.OldCityTimeZone = parameters.Get<string>("OldCityTimeZone"); // assign to DTO
            return dto;
        }



        #region unvailabel slots



        public async Task<RepositoryResponse<List<UnavailableSlotDto>>> GetUnavailableSlots(int teacherId)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetUnavailableSlots);
            parameters.Add("TeacherId", teacherId);
            string sql = parameters.ToExecString(SP_Names.Sp_Teacher);
            var items = (await _unitOfWork.GetManyAsync<UnavailableSlotDto>(SP_Names.Sp_Teacher, parameters)).ToList();
            return new RepositoryResponse<List<UnavailableSlotDto>>(items, items.Count);
        }

        public async Task<UnavailableSlotDto> InsertUnAvailableSlot(UnavailableSlotDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.InsertUnAvailableSlot);

            parameters.Add("Id", dto.TeacherId);
            parameters.Add("Start", dto.Start);
            parameters.Add("End", dto.End);

            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.Sp_Teacher);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Teacher, parameters);

            int insertedId = parameters.Get<int>("InsertedId");
            dto.Id = insertedId;

            return dto;
        }
        #endregion
    }
}
