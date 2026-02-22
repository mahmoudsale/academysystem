using Academy.Model.Dto.Session;

namespace Academy.Model.Dto.User
{
    public class CurrentUser
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public int UserType { get; set; }
        public int UserContextId { get; set; }
        public int CompanyId { get; set; }
        public string PasswordText { get; set; }

        // Computed properties (readonly)
        public bool IsStudent => UserType == (int)UserTypeEnum.Student;
        public bool IsTeacher => UserType == (int)UserTypeEnum.Teacher;
        public bool IsFamily => UserType == (int)UserTypeEnum.Family;
        public bool IsAdmin => UserType != (int)UserTypeEnum.Teacher && UserType != (int)UserTypeEnum.Student && UserType != (int)UserTypeEnum.Family;
        public string TypeTitle => UserType switch
        {
            (int)UserTypeEnum.Student => "StudentType",
            (int)UserTypeEnum.Teacher => "TeacherType",
            (int)UserTypeEnum.Family => "FamilyType",
            _ => "AdminType"
        };

    }
}
