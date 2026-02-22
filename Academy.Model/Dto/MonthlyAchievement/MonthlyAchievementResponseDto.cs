using Academy.Models.Models;

namespace Academy.Model.Dto.MonthlyAchievement
{
    public class MonthlyAchievementResponseDto : EntityBase
    {
        public int Id { get; set; }
        public int Month { get; set; }
        public string MonthNameAr { get; set; }
        public string MonthNameEng { get; set; }
        public int Year { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int Status { get; set; }
        public string StatusTitleArabic { get; set; }
        public string StatusTitleEnglish { get; set; }
        public string MemorizationInitialNote { get; set; }
        public string MemorizationAchievmentPercentage { get; set; }
        public string MemorizationAnotherNote { get; set; }

        public string RevisionInitialNote { get; set; }
        public string RevisionAchievmentPercentage { get; set; }
        public string RevisionAnotherNote { get; set; }

        public string RecitationInitialNote { get; set; }
        public string RecitationAchievmentPercentage { get; set; }
        public string RecitationAnotherNote { get; set; }

        public string QaidaBaghdadyahInitialNote { get; set; }
        public string QaidaBaghdadyahAchievmentPercentage { get; set; }
        public string QaidaBaghdadyahAnotherNote { get; set; }

        public string TajweedRulesInitialNote { get; set; }
        public string TajweedRulesAchievmentPercentage { get; set; }
        public string TajweedRulesAnotherNote { get; set; }

        public string AqidahInitialNote { get; set; }
        public string AqidahAchievmentPercentage { get; set; }
        public string AqidahAnotherNote { get; set; }

        public string FiqhInitialNote { get; set; }
        public string FiqhAchievmentPercentage { get; set; }
        public string FiqhAnotherNote { get; set; }

        public string SirahInitialNote { get; set; }
        public string SirahAchievmentPercentage { get; set; }
        public string SirahAnotherNote { get; set; }

        public string HadithInitialNote { get; set; }
        public string HadithAchievmentPercentage { get; set; }
        public string HadithAnotherNote { get; set; }

        public string TafseerInitialNote { get; set; }
        public string TafseerAchievmentPercentage { get; set; }
        public string TafseerAnotherNote { get; set; }

        public string DuaInitialNote { get; set; }
        public string DuaAchievmentPercentage { get; set; }
        public string DuaAnotherNote { get; set; }

        public string OtherInitialNote { get; set; }
        public string OtherAchievmentPercentage { get; set; }
        public string OtherAnotherNote { get; set; }

        public string AlarabiyaBaynYadaikInitialNote { get; set; }
        public string AlarabiyaBaynYadaikAchievmentPercentage { get; set; }
        public string AlarabiyaBaynYadaikAnotherNote { get; set; }

        public string NahwInitialNote { get; set; }
        public string NahwAchievmentPercentage { get; set; }
        public string NahwAnotherNote { get; set; }

        public string SarfInitialNote { get; set; }
        public string SarfAchievmentPercentage { get; set; }
        public string SarfAnotherNote { get; set; }


        public string StudentNote { get; set; }
        public string StudentNoteAfterTeacherFillReport { get; set; }

    }
}
