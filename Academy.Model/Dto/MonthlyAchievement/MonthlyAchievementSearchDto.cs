namespace Academy.Model.Dto.MonthlyAchievement
{
    public class MonthlyAchievementSearchDto : SearchDto
    {
        public int? StatusId { get; set; }
        public int? TeacherId { get; set; }
        public int? StudentId { get; set; }
        public int? YearId { get; set; }
        public int? MonthId { get; set; }


    }
}
