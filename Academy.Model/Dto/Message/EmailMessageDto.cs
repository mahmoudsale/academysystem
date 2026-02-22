using Academy.Model.Resources;
using Academy.Models.Models;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Message
{
    public class EmailMessageDto : EntityBase
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string To { get; set; }
        public string Message { get; set; }
        public int Class { get; set; }
        public bool HasAttachment { get; set; }
        public DateTime SendDate { get; set; }
        public string FileNames { get; set; }
    }

    public enum EmailReciverClass
    {
        All = 0,
        [Display(Name = "AfwahStudents", ResourceType = typeof(ModelResources))]
        AfwahStudents = 1,
        [Display(Name = "ShorouqStudents", ResourceType = typeof(ModelResources))]
        ShorouqStudents = 2,
        [Display(Name = "AfwahTeachers", ResourceType = typeof(ModelResources))]
        AfwahTeachers = 3,
        [Display(Name = "ShorouqTeachers", ResourceType = typeof(ModelResources))]
        ShorouqTeachers = 4,


    }
}
