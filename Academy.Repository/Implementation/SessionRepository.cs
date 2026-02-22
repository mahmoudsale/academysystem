using Academy.Model.Dto.Dashboard;
using Academy.Model.Dto.Session;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class SessionRepository : ISessionRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public SessionRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public async Task<int> Delete(int Id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.PERMENANTDELETE);
            parameters.Add("Id", Id);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Session, parameters);
            return Id;
        }

        public async Task<RepositoryResponse<List<SessionResponseDto>>> GetAll(SessionSearchDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "ASC");

            parameters.Add("SessionDate", dto.SessionDate);

            parameters.Add("Date", dto.Date);
            parameters.Add("ToDate", dto.ToDate);
            parameters.Add("DateStudent", dto.DateStudent);
            parameters.Add("ToDateStudent", dto.ToDateStudent);
            parameters.Add("NavigationDirection", dto.NavigationDirection);

            parameters.Add("CalenderId", dto.CalenderId);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("SessionAttendenceStatus", dto.AttendenceStatusId);
            parameters.Add("YearId", dto.YearId);
            parameters.Add("MonthId", dto.MonthId);
            parameters.Add("RequiredStatus", dto.RequiredStatus);
            parameters.Add("Status", dto.Status);
            parameters.Add("SessionDay", dto.SessionDay);

            parameters.Add("InvoiceYear", dto.InvoiceYear);
            parameters.Add("InvoiceMonth", dto.InvoiceMonth);

            parameters.Add("TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.Sp_Session);
            var items = (await _unitOfWork.GetManyAsync<SessionResponseDto>(SP_Names.Sp_Session, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<SessionResponseDto>>(items, totalCount);
        }

        public async Task<SessionDto> GetById(int Id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<SessionDto>(SP_Names.Sp_Session, parameters);
            return result;
        }

        public async Task<SessionResponseDto> FindById(int Id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<SessionResponseDto>(SP_Names.Sp_Session, parameters);
            return result == null ? new SessionResponseDto() : result;
        }

        public async Task<bool> TeacherHasOverlap(DateTime fromDate, DateTime toDate, int TeacherId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.TeacherOverlap);
            parameters.Add("StartDate", fromDate);
            parameters.Add("EndDate", toDate);
            parameters.Add("TeacherId", TeacherId);
            string sql = parameters.ToExecString(SP_Names.Sp_Session);

            var result = await _unitOfWork.GetAsync<int>(SP_Names.Sp_Session, parameters);
            return result > 0;


        }

        public async Task<bool> StudentHasOverlap(DateTime fromDate, DateTime toDate, int StudentId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.StudentOverlap);
            parameters.Add("StartDate", fromDate);
            parameters.Add("EndDate", toDate);
            parameters.Add("TeacherId", StudentId);

            var result = await _unitOfWork.GetAsync<int>(SP_Names.Sp_Session, parameters);
            return result > 0;
        }

        public async Task<SessionDto> Insert(SessionDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Insert);

            parameters.Add("CalenderId", dto.CalenderId);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("CourseId", dto.CourseId);
            parameters.Add("Date", dto.Date);
            parameters.Add("ToDate", dto.ToDate);
            parameters.Add("DateStudent", dto.DateStudent);
            parameters.Add("ToDateStudent", dto.ToDateStudent);
            parameters.Add("Status", dto.Status);
            parameters.Add("SessionLink", dto.SessionLink);
            parameters.Add("CreationNote", dto.CreationNote);
            parameters.Add("HomeWork", dto.HomeWork);
            parameters.Add("StartDate", dto.StartDate);
            parameters.Add("EndDate", dto.EndDate);
            parameters.Add("StartNote", dto.StartNote);
            parameters.Add("TeacherHourAmount", dto.TeacherHourAmount);
            parameters.Add("StudentHourAmount", dto.StudentHourAmount);
            parameters.Add("IsPaidForTeacher", dto.IsPaidForTeacher);
            parameters.Add("IsPaidFromStudent", dto.IsPaidFromStudent);
            parameters.Add("IsStudentNotified", dto.IsStudentNotified);
            parameters.Add("StudentNotifiedAtDate", dto.StudentNotifiedAtDate);
            parameters.Add("IsTeacherNotified", dto.IsTeacherNotified);
            parameters.Add("TeacherNotifiedAtDate", dto.TeacherNotifiedAtDate);
            parameters.Add("ScheduleType", dto.ScheduleType);
            parameters.Add("InvoiceTypeForStudent", dto.InvoiceTypeForStudent);
            parameters.Add("InvoiceTypeForTeacher", dto.InvoiceTypeForTeacher);
            parameters.Add("IsNotClosedSessionNotified", dto.IsNotClosedSessionNotified);
            parameters.Add("NotClosedSessionNotifiedNotifiedAtDate", dto.NotClosedSessionNotifiedNotifiedAtDate);
            parameters.Add("CurrentSessionEvaluation", dto.CurrentSessionEvaluation);
            parameters.Add("OldHomeWorkEvaluation", dto.OldHomeWorkEvaluation);
            parameters.Add("SessionAttendenceStatus", dto.SessionAttendenceStatus);
            parameters.Add("SessionDurationForStudent", dto.SessionDurationForStudent);
            parameters.Add("SessionDurationForTeacher", dto.SessionDurationForTeacher);
            parameters.Add("InvoiceStatusForStudent", dto.InvoiceStatusForStudent);
            parameters.Add("InvoiceStatusForTeacher", dto.InvoiceStatusForTeacher);
            parameters.Add("SessionType", dto.SessionType);
            parameters.Add("InvoiceTypeForStudentInMonthlyInvoice", dto.InvoiceTypeForStudentInMonthlyInvoice);
            parameters.Add("SessionDay", dto.SessionDay);

            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("IsDeleted", 0);

            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Session, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<SessionDto> Update(SessionDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Update);
            parameters.Add("Id", dto.Id);

            parameters.Add("CalenderId", dto.CalenderId);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("CourseId", dto.CourseId);
            parameters.Add("Date", dto.Date);
            parameters.Add("ToDate", dto.ToDate);
            parameters.Add("DateStudent", dto.DateStudent);
            parameters.Add("ToDateStudent", dto.ToDateStudent);
            parameters.Add("Status", dto.Status);
            parameters.Add("SessionLink", dto.SessionLink);
            parameters.Add("CreationNote", dto.CreationNote);
            parameters.Add("HomeWork", dto.HomeWork);
            parameters.Add("StartDate", dto.StartDate);
            parameters.Add("EndDate", dto.EndDate);
            parameters.Add("StartNote", dto.StartNote);
            parameters.Add("TeacherHourAmount", dto.TeacherHourAmount);
            parameters.Add("StudentHourAmount", dto.StudentHourAmount);
            parameters.Add("IsPaidForTeacher", dto.IsPaidForTeacher);
            parameters.Add("IsPaidFromStudent", dto.IsPaidFromStudent);
            parameters.Add("IsStudentNotified", dto.IsStudentNotified);
            parameters.Add("StudentNotifiedAtDate", dto.StudentNotifiedAtDate);
            parameters.Add("IsTeacherNotified", dto.IsTeacherNotified);
            parameters.Add("TeacherNotifiedAtDate", dto.TeacherNotifiedAtDate);
            parameters.Add("ScheduleType", dto.ScheduleType);
            parameters.Add("InvoiceTypeForStudent", dto.InvoiceTypeForStudent);
            parameters.Add("InvoiceTypeForTeacher", dto.InvoiceTypeForTeacher);
            parameters.Add("IsNotClosedSessionNotified", dto.IsNotClosedSessionNotified);
            parameters.Add("NotClosedSessionNotifiedNotifiedAtDate", dto.NotClosedSessionNotifiedNotifiedAtDate);
            parameters.Add("CurrentSessionEvaluation", dto.CurrentSessionEvaluation);
            parameters.Add("OldHomeWorkEvaluation", dto.OldHomeWorkEvaluation);
            parameters.Add("SessionAttendenceStatus", dto.SessionAttendenceStatus);
            parameters.Add("SessionDurationForStudent", dto.SessionDurationForStudent);
            parameters.Add("SessionDurationForTeacher", dto.SessionDurationForTeacher);
            parameters.Add("InvoiceStatusForStudent", dto.InvoiceStatusForStudent);
            parameters.Add("InvoiceStatusForTeacher", dto.InvoiceStatusForTeacher);
            parameters.Add("SessionType", dto.SessionType);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);
            parameters.Add("IsDeleted", dto.IsDeleted);
            parameters.Add("InvoiceMonth", dto.InvoiceMonth);
            parameters.Add("InvoiceYear", dto.InvoiceYear);
            parameters.Add("CreditMinues", dto.CreditMinues);
            parameters.Add("CreditAmount", dto.CreditAmount);
            parameters.Add("DebitMinutes", dto.DebitMinutes);
            parameters.Add("DebitAmount", dto.DebitAmount);
            parameters.Add("InvoiceTypeForStudentInMonthlyInvoice", dto.InvoiceTypeForStudentInMonthlyInvoice);
            parameters.Add("SessionDay", dto.SessionDay);
            parameters.Add("SessionDurationForStudentInMonthlyInvoice", dto.SessionDurationForStudentInMonthlyInvoice);


            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_Session, parameters);
            return dto;
        }



        public async Task<DashboardSummary> DashboardSummary(int yearId, int monthId, int UserType, int UserContextId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetDashboardSummary);
            parameters.Add("YearId", yearId);
            parameters.Add("MonthId", monthId);
            parameters.Add("UserType", UserType);
            parameters.Add("UserContextId", UserContextId);
            string sql = parameters.ToExecString(SP_Names.Sp_Dashboard);
            var result = await _unitOfWork.GetAsync<DashboardSummary>(SP_Names.Sp_Dashboard, parameters);
            return result == null ? new DashboardSummary() : result;
        }
    }
}
