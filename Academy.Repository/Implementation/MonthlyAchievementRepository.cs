using Academy.Model.Dto.MonthlyAchievement;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class MonthlyAchievementRepository : IMonthlyAchievementRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public MonthlyAchievementRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public async Task<int> Delete(int Id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            parameters.Add("ModifiedBy", 1); // or use current user
            parameters.Add("ModifiedDate", DateTime.Now);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_MonthlyAchievement, parameters);
            return Id;
        }

        public async Task<RepositoryResponse<List<MonthlyAchievementResponseDto>>> GetAll(MonthlyAchievementSearchDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            //parameters.Add("SortDir", dto.SortDir ?? "DESC");

            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("Month", dto.MonthId);
            parameters.Add("Year", dto.YearId);
            parameters.Add("Status", dto.StatusId);

            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);

            var items = (await _unitOfWork.GetManyAsync<MonthlyAchievementResponseDto>(SP_Names.Sp_MonthlyAchievement, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<MonthlyAchievementResponseDto>>(items, totalCount);
        }

        public async Task<MonthlyAchievementDto> GetById(int Id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);

            var result = await _unitOfWork.GetAsync<MonthlyAchievementDto>(SP_Names.Sp_MonthlyAchievement, parameters);
            return result;
        }

        public async Task<MonthlyAchievementDto> Insert(MonthlyAchievementDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Insert);

            parameters.Add("Month", dto.Month);
            parameters.Add("Year", dto.Year);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("Status", dto.Status);

            parameters.Add("MemorizationInitialNote", dto.MemorizationInitialNote);
            parameters.Add("MemorizationAchievmentPercentage", dto.MemorizationAchievmentPercentage);
            parameters.Add("MemorizationAnotherNote", dto.MemorizationAnotherNote);

            parameters.Add("RevisionInitialNote", dto.RevisionInitialNote);
            parameters.Add("RevisionAchievmentPercentage", dto.RevisionAchievmentPercentage);
            parameters.Add("RevisionAnotherNote", dto.RevisionAnotherNote);

            parameters.Add("RecitationInitialNote", dto.RecitationInitialNote);
            parameters.Add("RecitationAchievmentPercentage", dto.RecitationAchievmentPercentage);
            parameters.Add("RecitationAnotherNote", dto.RecitationAnotherNote);

            parameters.Add("QaidaBaghdadyahInitialNote", dto.QaidaBaghdadyahInitialNote);
            parameters.Add("QaidaBaghdadyahAchievmentPercentage", dto.QaidaBaghdadyahAchievmentPercentage);
            parameters.Add("QaidaBaghdadyahAnotherNote", dto.QaidaBaghdadyahAnotherNote);

            parameters.Add("TajweedRulesInitialNote", dto.TajweedRulesInitialNote);
            parameters.Add("TajweedRulesAchievmentPercentage", dto.TajweedRulesAchievmentPercentage);
            parameters.Add("TajweedRulesAnotherNote", dto.TajweedRulesAnotherNote);

            parameters.Add("AqidahInitialNote", dto.AqidahInitialNote);
            parameters.Add("AqidahAchievmentPercentage", dto.AqidahAchievmentPercentage);
            parameters.Add("AqidahAnotherNote", dto.AqidahAnotherNote);

            parameters.Add("FiqhInitialNote", dto.FiqhInitialNote);
            parameters.Add("FiqhAchievmentPercentage", dto.FiqhAchievmentPercentage);
            parameters.Add("FiqhAnotherNote", dto.FiqhAnotherNote);

            parameters.Add("SirahInitialNote", dto.SirahInitialNote);
            parameters.Add("SirahAchievmentPercentage", dto.SirahAchievmentPercentage);
            parameters.Add("SirahAnotherNote", dto.SirahAnotherNote);

            parameters.Add("HadithInitialNote", dto.HadithInitialNote);
            parameters.Add("HadithAchievmentPercentage", dto.HadithAchievmentPercentage);
            parameters.Add("HadithAnotherNote", dto.HadithAnotherNote);

            parameters.Add("TafseerInitialNote", dto.TafseerInitialNote);
            parameters.Add("TafseerAchievmentPercentage", dto.TafseerAchievmentPercentage);
            parameters.Add("TafseerAnotherNote", dto.TafseerAnotherNote);

            parameters.Add("DuaInitialNote", dto.DuaInitialNote);
            parameters.Add("DuaAchievmentPercentage", dto.DuaAchievmentPercentage);
            parameters.Add("DuaAnotherNote", dto.DuaAnotherNote);

            parameters.Add("OtherInitialNote", dto.OtherInitialNote);
            parameters.Add("OtherAchievmentPercentage", dto.OtherAchievmentPercentage);
            parameters.Add("OtherAnotherNote", dto.OtherAnotherNote);

            parameters.Add("AlarabiyaBaynYadaikInitialNote", dto.AlarabiyaBaynYadaikInitialNote);
            parameters.Add("AlarabiyaBaynYadaikAchievmentPercentage", dto.AlarabiyaBaynYadaikAchievmentPercentage);
            parameters.Add("AlarabiyaBaynYadaikAnotherNote", dto.AlarabiyaBaynYadaikAnotherNote);

            parameters.Add("NahwInitialNote", dto.NahwInitialNote);
            parameters.Add("NahwAchievmentPercentage", dto.NahwAchievmentPercentage);
            parameters.Add("NahwAnotherNote", dto.NahwAnotherNote);

            parameters.Add("SarfInitialNote", dto.SarfInitialNote);
            parameters.Add("SarfAchievmentPercentage", dto.SarfAchievmentPercentage);
            parameters.Add("SarfAnotherNote", dto.SarfAnotherNote);

            parameters.Add("StudentNote", dto.StudentNote);
            parameters.Add("StudentNoteAfterTeacherFillReport", dto.StudentNoteAfterTeacherFillReport);

            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_MonthlyAchievement, parameters);
            dto.Id = parameters.Get<int>("InsertedId");

            return dto;
        }

        public async Task<MonthlyAchievementDto> Update(MonthlyAchievementDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Update);
            parameters.Add("Id", dto.Id);

            parameters.Add("Month", dto.Month);
            parameters.Add("Year", dto.Year);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("TeacherId", dto.TeacherId);
            parameters.Add("Status", dto.Status);

            parameters.Add("MemorizationInitialNote", dto.MemorizationInitialNote);
            parameters.Add("MemorizationAchievmentPercentage", dto.MemorizationAchievmentPercentage);
            parameters.Add("MemorizationAnotherNote", dto.MemorizationAnotherNote);

            parameters.Add("RevisionInitialNote", dto.RevisionInitialNote);
            parameters.Add("RevisionAchievmentPercentage", dto.RevisionAchievmentPercentage);
            parameters.Add("RevisionAnotherNote", dto.RevisionAnotherNote);

            parameters.Add("RecitationInitialNote", dto.RecitationInitialNote);
            parameters.Add("RecitationAchievmentPercentage", dto.RecitationAchievmentPercentage);
            parameters.Add("RecitationAnotherNote", dto.RecitationAnotherNote);

            parameters.Add("QaidaBaghdadyahInitialNote", dto.QaidaBaghdadyahInitialNote);
            parameters.Add("QaidaBaghdadyahAchievmentPercentage", dto.QaidaBaghdadyahAchievmentPercentage);
            parameters.Add("QaidaBaghdadyahAnotherNote", dto.QaidaBaghdadyahAnotherNote);

            parameters.Add("TajweedRulesInitialNote", dto.TajweedRulesInitialNote);
            parameters.Add("TajweedRulesAchievmentPercentage", dto.TajweedRulesAchievmentPercentage);
            parameters.Add("TajweedRulesAnotherNote", dto.TajweedRulesAnotherNote);

            parameters.Add("AqidahInitialNote", dto.AqidahInitialNote);
            parameters.Add("AqidahAchievmentPercentage", dto.AqidahAchievmentPercentage);
            parameters.Add("AqidahAnotherNote", dto.AqidahAnotherNote);

            parameters.Add("FiqhInitialNote", dto.FiqhInitialNote);
            parameters.Add("FiqhAchievmentPercentage", dto.FiqhAchievmentPercentage);
            parameters.Add("FiqhAnotherNote", dto.FiqhAnotherNote);

            parameters.Add("SirahInitialNote", dto.SirahInitialNote);
            parameters.Add("SirahAchievmentPercentage", dto.SirahAchievmentPercentage);
            parameters.Add("SirahAnotherNote", dto.SirahAnotherNote);

            parameters.Add("HadithInitialNote", dto.HadithInitialNote);
            parameters.Add("HadithAchievmentPercentage", dto.HadithAchievmentPercentage);
            parameters.Add("HadithAnotherNote", dto.HadithAnotherNote);

            parameters.Add("TafseerInitialNote", dto.TafseerInitialNote);
            parameters.Add("TafseerAchievmentPercentage", dto.TafseerAchievmentPercentage);
            parameters.Add("TafseerAnotherNote", dto.TafseerAnotherNote);

            parameters.Add("DuaInitialNote", dto.DuaInitialNote);
            parameters.Add("DuaAchievmentPercentage", dto.DuaAchievmentPercentage);
            parameters.Add("DuaAnotherNote", dto.DuaAnotherNote);

            parameters.Add("OtherInitialNote", dto.OtherInitialNote);
            parameters.Add("OtherAchievmentPercentage", dto.OtherAchievmentPercentage);
            parameters.Add("OtherAnotherNote", dto.OtherAnotherNote);

            parameters.Add("AlarabiyaBaynYadaikInitialNote", dto.AlarabiyaBaynYadaikInitialNote);
            parameters.Add("AlarabiyaBaynYadaikAchievmentPercentage", dto.AlarabiyaBaynYadaikAchievmentPercentage);
            parameters.Add("AlarabiyaBaynYadaikAnotherNote", dto.AlarabiyaBaynYadaikAnotherNote);

            parameters.Add("NahwInitialNote", dto.NahwInitialNote);
            parameters.Add("NahwAchievmentPercentage", dto.NahwAchievmentPercentage);
            parameters.Add("NahwAnotherNote", dto.NahwAnotherNote);

            parameters.Add("SarfInitialNote", dto.SarfInitialNote);
            parameters.Add("SarfAchievmentPercentage", dto.SarfAchievmentPercentage);
            parameters.Add("SarfAnotherNote", dto.SarfAnotherNote);

            parameters.Add("StudentNote", dto.StudentNote);
            parameters.Add("StudentNoteAfterTeacherFillReport", dto.StudentNoteAfterTeacherFillReport);

            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_MonthlyAchievement, parameters);
            return dto;
        }

    }
}
