using Academy.Model.Dto.Lookup;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;

namespace Academy.Repository.Implementation
{
    public class LookupRepository : ILookupRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public LookupRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public async Task<RepositoryResponse<List<Lookup>>> GetCourseList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllCourses);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetLanguageList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllLanguages);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetSalaryStatusList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetSalaryStatusList);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetCityList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetCityList);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetCurrencyList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetCurrencyList);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();
            string sql = parameters.ToExecString(SP_Names.Sp_Lookup);
            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetPostCategories()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetPostCategories);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();
            string sql = parameters.ToExecString(SP_Names.Sp_Lookup);
            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetFamilyList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetFamilyList);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();
            string sql = parameters.ToExecString(SP_Names.Sp_Lookup);
            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetEvaluationList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllEvaluations);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetInvoiceStatusList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllInvoiceStatus);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetInvoiceTypeList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllInvoiceType);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetMonthsList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllMonths);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetSessionAttendenceList(string? RequiredCodes = null)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllSessionAttendence);
            parameters.Add("RequiredCodes", RequiredCodes);
            string sql = parameters.ToExecString(SP_Names.Sp_Lookup);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetMonthlyReportStatusList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetMonthlyReportStatusList);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetSessionDurationList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllSessionDuration);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetSessionStatusList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllSessionStatus);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetStudentList(int? TeacherId = null)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllStudent);
            parameters.Add("TeacherId", TeacherId);
            string sql = parameters.ToExecString(SP_Names.Sp_Lookup);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();
            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetTeacherList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllTeacher);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }

        public async Task<RepositoryResponse<List<Lookup>>> GetYearList()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAllYear);
            var items = (await _unitOfWork.GetManyAsync<Lookup>(SP_Names.Sp_Lookup, parameters)).ToList();

            return new RepositoryResponse<List<Lookup>>(items, items.Count);
        }
    }
}
