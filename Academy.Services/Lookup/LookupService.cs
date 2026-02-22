using Academy.Repository.Interface;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;

namespace Academy.Services.Lookup
{
    public class LookupService : ILookupService
    {
        private readonly IRepositoryWrapper repository;
        private readonly IMemoryCache cache;
        public LookupService(IRepositoryWrapper repository, IMemoryCache cache)
        {
            this.repository = repository;
            this.cache = cache;
        }

        private async Task<List<SelectListItem>> GetCachedLookupAsync(string cacheKey, Func<Task<List<SelectListItem>>> fetchFunction, int minutes = 60)
        {
            if (!cache.TryGetValue(cacheKey, out List<SelectListItem> cachedList))
            {
                cachedList = await fetchFunction();

                var options = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(minutes));

                cache.Set(cacheKey, cachedList, options);
            }

            return cachedList;
        }



        // 🔹 All Lookup Functions with caching

        public Task<List<SelectListItem>> GetCourseList() =>
            GetCachedLookupAsync("CourseList", async () =>
            {
                var result = await repository.lookupRepository.GetCourseList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetLanguageList() =>
            GetCachedLookupAsync("LanguageList", async () =>
            {
                var result = await repository.lookupRepository.GetLanguageList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetSalaryStatusList() =>
            GetCachedLookupAsync("SalaryStatusList", async () =>
            {
                var result = await repository.lookupRepository.GetSalaryStatusList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetCityList() =>
            GetCachedLookupAsync("CityList", async () =>
            {
                var result = await repository.lookupRepository.GetCityList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetCurrencyList() =>
            GetCachedLookupAsync("CurrencyList", async () =>
            {
                var result = await repository.lookupRepository.GetCurrencyList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetPostCategories() =>
            GetCachedLookupAsync("GetPostCategories", async () =>
            {
                var result = await repository.lookupRepository.GetPostCategories();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetEvaluationList() =>
            GetCachedLookupAsync("EvaluationList", async () =>
            {
                var result = await repository.lookupRepository.GetEvaluationList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetInvoiceStatusList() =>
            GetCachedLookupAsync("InvoiceStatusList", async () =>
            {
                var result = await repository.lookupRepository.GetInvoiceStatusList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetInvoiceTypeList() =>
            GetCachedLookupAsync("InvoiceTypeList", async () =>
            {
                var result = await repository.lookupRepository.GetInvoiceTypeList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetMonthsList() =>
            GetCachedLookupAsync("MonthsList", async () =>
            {
                var result = await repository.lookupRepository.GetMonthsList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetSessionAttendenceList(string? RequiredCodes = null) =>
            GetCachedLookupAsync($"SessionAttendenceList_{RequiredCodes}", async () =>
            {
                var result = await repository.lookupRepository.GetSessionAttendenceList(RequiredCodes);
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetMonthlyReportStatusList() =>
            GetCachedLookupAsync("MonthlyReportStatusList", async () =>
            {
                var result = await repository.lookupRepository.GetMonthlyReportStatusList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetSessionDurationList() =>
            GetCachedLookupAsync("SessionDurationList", async () =>
            {
                var result = await repository.lookupRepository.GetSessionDurationList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetSessionStatusList() =>
            GetCachedLookupAsync("SessionStatusList", async () =>
            {
                var result = await repository.lookupRepository.GetSessionStatusList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetStudentList(int? TeacherId = null) =>
            GetCachedLookupAsync($"StudentList_{TeacherId ?? 0}", async () =>
            {
                var result = await repository.lookupRepository.GetStudentList(TeacherId);
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetTeacherList() =>
            GetCachedLookupAsync("TeacherList", async () =>
            {
                var result = await repository.lookupRepository.GetTeacherList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetYearList() =>
            GetCachedLookupAsync("YearList", async () =>
            {
                var result = await repository.lookupRepository.GetYearList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        public Task<List<SelectListItem>> GetFamilyList() =>
            GetCachedLookupAsync("FamilyList", async () =>
            {
                var result = await repository.lookupRepository.GetFamilyList();
                return result?.Data?.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                       ?? new List<SelectListItem>();
            });

        //public async Task<List<SelectListItem>> GetCourseList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetCourseList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}
        //public async Task<List<SelectListItem>> GetLanguageList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetLanguageList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}
        //public async Task<List<SelectListItem>> GetSalaryStatusList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetSalaryStatusList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}
        //public async Task<List<SelectListItem>> GetCityList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetCityList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}
        //public async Task<List<SelectListItem>> GetCurrencyList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetCurrencyList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetEvaluationList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetEvaluationList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetInvoiceStatusList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetInvoiceStatusList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetInvoiceTypeList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetInvoiceTypeList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetMonthsList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetMonthsList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetSessionAttendenceList(string? RequiredCodes = null)
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetSessionAttendenceList(RequiredCodes);
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetMonthlyReportStatusList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetMonthlyReportStatusList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetSessionDurationList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetSessionDurationList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetSessionStatusList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetSessionStatusList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetStudentList(int? TeacherId = null)
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetStudentList(TeacherId);
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetTeacherList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetTeacherList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}

        //public async Task<List<SelectListItem>> GetYearList()
        //{
        //    try
        //    {
        //        var result = await repository.lookupRepository.GetYearList();
        //        var data = result != null && result.Data != null && result.Data.Count > 0 ? result.Data.Select(x => new SelectListItem
        //        {
        //            Value = x.Id.ToString(),
        //            Text = x.Name,
        //        }).ToList() : new List<SelectListItem>();
        //        return data;

        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<SelectListItem>();
        //    }
        //}
    }
}
