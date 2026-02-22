using Academy.Model.Dto.Session;

namespace Academy.Model.Dto.Salary
{
    public class SalaryDetails
    {
        public TeacherResponseSalaryDto SalaryInfo { get; set; }
        public List<SessionResponseDto> Sessions { get; set; }
    }
}
