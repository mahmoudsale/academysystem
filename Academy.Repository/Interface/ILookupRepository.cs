using Academy.Model.Dto.Lookup;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ILookupRepository
    {
        Task<RepositoryResponse<List<Lookup>>> GetEvaluationList();
        Task<RepositoryResponse<List<Lookup>>> GetSessionStatusList();
        Task<RepositoryResponse<List<Lookup>>> GetSessionAttendenceList(string? RequiredCodes = null);
        Task<RepositoryResponse<List<Lookup>>> GetMonthlyReportStatusList();

        Task<RepositoryResponse<List<Lookup>>> GetInvoiceStatusList();
        Task<RepositoryResponse<List<Lookup>>> GetInvoiceTypeList();
        Task<RepositoryResponse<List<Lookup>>> GetSessionDurationList();
        Task<RepositoryResponse<List<Lookup>>> GetMonthsList();
        Task<RepositoryResponse<List<Lookup>>> GetYearList();
        Task<RepositoryResponse<List<Lookup>>> GetStudentList(int? TeacherId = null);
        Task<RepositoryResponse<List<Lookup>>> GetTeacherList();
        Task<RepositoryResponse<List<Lookup>>> GetCourseList();
        Task<RepositoryResponse<List<Lookup>>> GetLanguageList();
        Task<RepositoryResponse<List<Lookup>>> GetSalaryStatusList();
        Task<RepositoryResponse<List<Lookup>>> GetCityList();
        Task<RepositoryResponse<List<Lookup>>> GetCurrencyList();
        Task<RepositoryResponse<List<Lookup>>> GetPostCategories();
        Task<RepositoryResponse<List<Lookup>>> GetFamilyList();

    }
}
