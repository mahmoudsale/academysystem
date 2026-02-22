using Academy.Model.Dto.Calender;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class CalenderRepository : ICalenderRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public CalenderRepository(IGenericDapperRepository genericConnectionFactory)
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
            string sql = parameters.ToExecString(SP_Names.sp_Calender);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Calender, parameters);

            return Id;
        }

        public async Task<int> ActivateCalender(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.ActivateCalender);
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // or the current user id
            parameters.Add("ModifiedDate", DateTime.Now);
            string sql = parameters.ToExecString(SP_Names.sp_Calender);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Calender, parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<CalenderResponseDto>>> GetAll(CalenderSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            //parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("IsDeleted", dto.IsDeleted);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);

            var items = (await _unitOfWork.GetManyAsync<CalenderResponseDto>(SP_Names.sp_Calender, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<CalenderResponseDto>>(items, totalCount);
        }

        public async Task<CalenderDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.sp_Calender);
            var result = await _unitOfWork.GetAsync<CalenderDto>(SP_Names.sp_Calender, parameters);
            return result;
        }

        public async Task<CalenderResponseDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<CalenderResponseDto>(SP_Names.sp_Calender, parameters);
            return result;
        }

        public async Task<CalenderDto> Insert(CalenderDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);
            parameters.Add("Id", dto.Id);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("CourseId", dto.CourseId);
            parameters.Add("Date", dto.Date);

            parameters.Add("SaturDay", dto.SaturDay);
            parameters.Add("SaturDayFromTime", dto.SaturDayFromTime);
            parameters.Add("SaturDayToTime", dto.SaturDayToTime);

            parameters.Add("SunDay", dto.SunDay);
            parameters.Add("SunDayFromTime", dto.SunDayFromTime);
            parameters.Add("SunDayToTime", dto.SunDayToTime);

            parameters.Add("MonDay", dto.MonDay);
            parameters.Add("MonDayFromTime", dto.MonDayFromTime);
            parameters.Add("MonDayToTime", dto.MonDayToTime);

            parameters.Add("Tuesday", dto.Tuesday);
            parameters.Add("TuesDayFromTime", dto.TuesDayFromTime);
            parameters.Add("TuesDayToTime", dto.TuesDayToTime);

            parameters.Add("Wednesday", dto.Wednesday);
            parameters.Add("WednesdayFromTime", dto.WednesdayFromTime);
            parameters.Add("WednesdayToTime", dto.WednesdayToTime);

            parameters.Add("Thursday", dto.Thursday);
            parameters.Add("ThursdayFromTime", dto.ThursdayFromTime);
            parameters.Add("ThursdayToTime", dto.ThursdayToTime);

            parameters.Add("Friday", dto.Friday);
            parameters.Add("FridayFromTime", dto.FridayFromTime);
            parameters.Add("FridayToTime", dto.FridayToTime);

            parameters.Add("CreationNote", dto.CreationNote);
            parameters.Add("SessionLink", dto.SessionLink);

            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.sp_Calender);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Calender, parameters);

            int insertedId = parameters.Get<int>("InsertedId");
            dto.Id = insertedId;

            return dto;
        }



        public async Task<CalenderDto> Update(CalenderDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Update);

            parameters.Add("Id", dto.Id);

            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("CourseId", dto.CourseId);
            parameters.Add("Date", dto.Date);

            parameters.Add("SaturDay", dto.SaturDay);
            parameters.Add("SaturDayFromTime", dto.SaturDayFromTime);
            parameters.Add("SaturDayToTime", dto.SaturDayToTime);

            parameters.Add("SunDay", dto.SunDay);
            parameters.Add("SunDayFromTime", dto.SunDayFromTime);
            parameters.Add("SunDayToTime", dto.SunDayToTime);

            parameters.Add("MonDay", dto.MonDay);
            parameters.Add("MonDayFromTime", dto.MonDayFromTime);
            parameters.Add("MonDayToTime", dto.MonDayToTime);

            parameters.Add("Tuesday", dto.Tuesday);
            parameters.Add("TuesDayFromTime", dto.TuesDayFromTime);
            parameters.Add("TuesDayToTime", dto.TuesDayToTime);

            parameters.Add("Wednesday", dto.Wednesday);
            parameters.Add("WednesdayFromTime", dto.WednesdayFromTime);
            parameters.Add("WednesdayToTime", dto.WednesdayToTime);

            parameters.Add("Thursday", dto.Thursday);
            parameters.Add("ThursdayFromTime", dto.ThursdayFromTime);
            parameters.Add("ThursdayToTime", dto.ThursdayToTime);

            parameters.Add("Friday", dto.Friday);
            parameters.Add("FridayFromTime", dto.FridayFromTime);
            parameters.Add("FridayToTime", dto.FridayToTime);

            parameters.Add("CreationNote", dto.CreationNote);
            parameters.Add("SessionLink", dto.SessionLink);

            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Calender, parameters);

            return dto;
        }

    }
}
