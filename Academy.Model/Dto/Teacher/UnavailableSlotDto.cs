using Academy.Models.Models;

namespace Academy.Model.Dto.Teacher
{
    public class UnavailableSlotDto : EntityBase
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }



    }
}