using Microsoft.AspNetCore.Mvc.Rendering;

namespace Academy.Services.Lookup
{
    public interface ILookupService
    {
        Task<List<SelectListItem>> GetEvaluationList();
        Task<List<SelectListItem>> GetSessionStatusList();
        Task<List<SelectListItem>> GetSessionAttendenceList(string? RequiredCodes = null);
        Task<List<SelectListItem>> GetMonthlyReportStatusList();
        Task<List<SelectListItem>> GetInvoiceStatusList();
        Task<List<SelectListItem>> GetInvoiceTypeList();
        Task<List<SelectListItem>> GetSessionDurationList();
        Task<List<SelectListItem>> GetMonthsList();
        Task<List<SelectListItem>> GetYearList();
        Task<List<SelectListItem>> GetStudentList(int? TeacherId = null);
        Task<List<SelectListItem>> GetTeacherList();
        Task<List<SelectListItem>> GetCourseList();
        Task<List<SelectListItem>> GetLanguageList();
        Task<List<SelectListItem>> GetSalaryStatusList();
        Task<List<SelectListItem>> GetCityList();
        Task<List<SelectListItem>> GetCurrencyList();
        Task<List<SelectListItem>> GetPostCategories();
        Task<List<SelectListItem>> GetFamilyList();





    }
}
