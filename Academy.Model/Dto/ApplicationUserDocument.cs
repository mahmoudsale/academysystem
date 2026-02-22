using Academy.Model.Dto.Document;
using Academy.Model.Dto.User;

namespace Academy.Models.Models
{
    public class ApplicationUserDocument : EntityBase
    {
        public int DocumentId { get; set; }

        public DocumentDto Document { get; set; }

        public Guid UserId { get; set; }
        public UserDto User { get; set; }


    }
    public class ApplicationUserDocumentCategory : EntityBase
    {
        public int CategoryId { get; set; }

        public DocumentCategoryDto Category { get; set; }

        public Guid UserId { get; set; }
        public UserDto User { get; set; }


    }

}
