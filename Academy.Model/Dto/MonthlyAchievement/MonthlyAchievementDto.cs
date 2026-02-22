using Academy.Model.Resources;
using Academy.Models.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.MonthlyAchievement
{
    public class MonthlyAchievementDto : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "MonthIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Month", ResourceType = typeof(ModelResources))]
        public int Month { get; set; }

        [Required(ErrorMessageResourceName = "YearIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Year", ResourceType = typeof(ModelResources))]
        public int Year { get; set; }

        [Required(ErrorMessageResourceName = "StudentNameIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "StudentName", ResourceType = typeof(ModelResources))]
        public int StudentId { get; set; }
        [Required(ErrorMessageResourceName = "TeacherNameIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TeacherName", ResourceType = typeof(ModelResources))]

        public int TeacherId { get; set; }
        public int Status { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? MemorizationInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? MemorizationAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? MemorizationAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? RevisionInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? RevisionAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? RevisionAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? RecitationInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? RecitationAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? RecitationAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? QaidaBaghdadyahInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? QaidaBaghdadyahAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? QaidaBaghdadyahAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? TajweedRulesInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? TajweedRulesAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? TajweedRulesAnotherNote { get; set; }


        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? AqidahInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? AqidahAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? AqidahAnotherNote { get; set; }



        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? FiqhInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? FiqhAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? FiqhAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? SirahInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? SirahAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? SirahAnotherNote { get; set; }


        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? HadithInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? HadithAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? HadithAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? TafseerInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? TafseerAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? TafseerAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? DuaInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? DuaAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? DuaAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? OtherInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? OtherAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? OtherAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? AlarabiyaBaynYadaikInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? AlarabiyaBaynYadaikAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? AlarabiyaBaynYadaikAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? NahwInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? NahwAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? NahwAnotherNote { get; set; }

        [Display(Name = "AchivementRequired", ResourceType = typeof(ModelResources))]
        public string? SarfInitialNote { get; set; }
        [Display(Name = "AchievmentPercentage", ResourceType = typeof(ModelResources))]
        public string? SarfAchievmentPercentage { get; set; }
        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? SarfAnotherNote { get; set; }


        public string? StudentNote { get; set; }
        public string? StudentNoteAfterTeacherFillReport { get; set; }



        [ValidateNever]
        public List<SelectListItem> StudentList { get; set; }

        [ValidateNever]
        public List<SelectListItem> TeacherList { get; set; }
        [ValidateNever]
        public List<SelectListItem> MonthsList { get; set; }
        [ValidateNever]
        public List<SelectListItem> YearsList { get; set; }



    }

    public enum MonthlyAchievmentReportStatus
    {

        Draft = 0,
        Approved = 1,
        Filled = 2,
        NoFilter = -1
    }
}
