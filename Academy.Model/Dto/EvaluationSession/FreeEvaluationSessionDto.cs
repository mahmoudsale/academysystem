using Academy.Models.Models;

namespace Academy.Model.Dto.EvaluationSession
{
    public class FreeEvaluationSessionDto : EntityBase
    {
        public int Id { get; set; }
        public string FirstStudentName { get; set; }

        public string FirstStudentGender { get; set; }

        public string FirstStudentAge { get; set; }

        public string SecondStudentName { get; set; }

        public string SecondStudentGender { get; set; }

        public string SecondStudentAge { get; set; }


        public string ThirdStudentName { get; set; }

        public string ThirdStudentGender { get; set; }


        public string ThirdStudentAge { get; set; }

        public string FourthStudentName { get; set; }

        public string FourthStudentGender { get; set; }

        public string FourthStudentAge { get; set; }

        public string ParentTitle { get; set; }

        public string ParentName { get; set; }

        public string EmailAdress { get; set; }

        public string CityName { get; set; }

        public string CountryName { get; set; }


        public string MobileNumber { get; set; }

        public string Howdidyouknowaboutus { get; set; }

        public string Message { get; set; }

        public string FirstStudentTeacher { get; set; }

        public string SecondStudentTeacher { get; set; }

        public string ThirdStudentTeacher { get; set; }

        public string FourthStudentTeacher { get; set; }



    }
}
