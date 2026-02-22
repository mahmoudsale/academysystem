using Academy.Model.Dto.Salary;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class SalaryRepository : ISalaryRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public SalaryRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "DELETE");
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // or your current user ID
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Salary, parameters);

            return Id;
        }

        public async Task<RepositoryResponse<List<TeacherResponseSalaryDto>>> GetAll(SalarySearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.AllSalary);
            parameters.Add("SubledgerId", dto.SubledgerId);
            parameters.Add("YearId", dto.YearId);
            parameters.Add("MonthId", dto.MonthId);

            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "Date");
            //parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.sp_Salary);
            var items = (await _unitOfWork.GetManyAsync<TeacherResponseSalaryDto>(SP_Names.sp_Salary, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<TeacherResponseSalaryDto>>(items, totalCount);
        }

        public async Task<TeacherSalaryDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<TeacherSalaryDto>(SP_Names.sp_Salary, parameters);
            return result;
        }

        public async Task<TeacherResponseSalaryDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<TeacherResponseSalaryDto>(SP_Names.sp_Salary, parameters);
            return result;
        }

        public async Task<TeacherSalaryDto> Insert(TeacherSalaryDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);
            parameters.Add("SubledgerId", dto.TeacherId);
            parameters.Add("YearId", dto.YearId);
            parameters.Add("MonthId", dto.MonthId);
            parameters.Add("TotalSessions", dto.TotalSessions);
            parameters.Add("TotalHours", dto.TotalHours);
            parameters.Add("TotalSalary", dto.TotalSalary);
            parameters.Add("FixedSalary", dto.FixedSalary);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.sp_Salary);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Salary, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }


        public async Task<TeacherSalaryDto> Update(TeacherSalaryDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Update);
            parameters.Add("Id", dto.Id);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("Year", dto.YearId);
            parameters.Add("Month", dto.MonthId);
            parameters.Add("TotalSessions", dto.TotalSessions);
            parameters.Add("TotalHours", dto.TotalHours);
            parameters.Add("TotalSalary", dto.TotalSalary);
            parameters.Add("FixedSalary", dto.FixedSalary);
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_Salary, parameters);

            return dto;
        }


    }
}
