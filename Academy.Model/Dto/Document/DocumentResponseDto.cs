using Academy.Models.Models;

namespace Academy.Model.Dto.Document
{
    public class DocumentResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string TitleAr { get; set; }
        public string TitleEng { get; set; }
        public string DescriptionAr { get; set; }
        public string DescriptionEng { get; set; }
        public byte[] Image { get; set; }
        public string FileName { get; set; }
        public int DocumentCategoryId { get; set; }
    }
}
