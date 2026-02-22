using Academy.Models.Models;

namespace Academy.Model.Dto.Document
{
    public class DocumentCategoryResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string TitleAr { get; set; }

        public string TitleEng { get; set; }
    }
}
