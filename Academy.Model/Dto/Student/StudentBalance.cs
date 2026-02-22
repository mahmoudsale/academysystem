using Academy.Models.Models;

namespace Academy.Model.Dto.Student
{
    public class StudentBalance : EntityBase
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
    }
}
