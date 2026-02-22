using Academy.Model.Dto.Calender;
using Academy.Model.Dto.City;
using Academy.Model.Dto.Currency;
using Academy.Model.Dto.Document;
using Academy.Model.Dto.EvaluationSession;
using Academy.Model.Dto.Financial;
using Academy.Model.Dto.Message;
using Academy.Model.Dto.MonthlyAchievement;
using Academy.Model.Dto.Post;
using Academy.Model.Dto.Session;
using Academy.Model.Dto.Student;
using Academy.Model.Dto.Teacher;
using Academy.Models.Models;
using System.Linq.Expressions;

namespace Academy.Repository.Interface
{
    public interface ICommonRepository
    {
        #region City
        Task<int> CreateCity(CityDto city);
        Task<int> UpdateCity(CityDto city);
        Task<int> DeleteCity(int id);
        Task<CityDto> FindCityByIdAsync(int id);
        Task<IQueryable<CityDto>> ListCityAsync();
        #endregion

        #region Post
        Task<int> CreatePost(PostDto post);
        Task<int> UpdatePost(PostDto post);
        Task<int> DeletePost(int id);
        Task<PostDto> FindPostByIdAsync(int id);
        Task<IQueryable<PostDto>> ListPostAsync();
        #endregion

        #region Student
        Task<int> CreateStudent(StudentDto student);
        Task<IQueryable<StudentDto>> ListStudentAsync();
        IQueryable<StudentDto> ListStudent();

        Task<int> UpdateStudent(StudentDto student);
        Task<int> DeleteStudent(int Id);
        Task<StudentDto> FindStudentByIdAsync(int Id);

        Task<IQueryable<StudentDto>> ListStudentAsync(Expression<Func<StudentDto, bool>> expression = null);
        #endregion

        #region Teacher
        Task<int> CreateTeacher(TeacherDto teacher);
        Task<int> UpdateTeacher(TeacherDto teacher);
        Task<int> DeleteTeacher(int Id);
        Task<TeacherDto> FindTeacherByIdAsync(int Id);
        Task<IQueryable<TeacherDto>> ListTeacherAsync();
        #endregion


        #region Currency
        Task<int> CreateCurrency(CurrencyDto Currency);
        Task<int> UpdateCurrency(CurrencyDto Currency);
        Task<int> DeleteCurrency(int Id);
        Task<CurrencyDto> FindCurrencyByIdAsync(int Id);
        Task<IQueryable<CurrencyDto>> ListCurrencyAsync();
        #endregion





        #region Document
        Task<int> CreateDocument(DocumentDto Document);
        Task<int> UpdateDocument(DocumentDto Document);
        Task<int> DeleteDocument(int Id);
        Task<DocumentDto> FindDocumentByIdAsync(int Id);
        Task<IQueryable<DocumentDto>> ListDocumentAsync();
        #endregion



        #region DocumentCategor
        Task<int> CreateDocumentCategory(DocumentCategoryDto DocumentCategory);
        Task<int> UpdateDocumentCategory(DocumentCategoryDto DocumentCategory);
        Task<int> DeleteDocumentCategory(int Id);
        Task<DocumentCategoryDto> FindDocumentCategoryByIdAsync(int Id);
        Task<IQueryable<DocumentCategoryDto>> ListDocumentCategoryAsync();
        #endregion


        #region EmailMessage
        Task<int> CreateEmailMessage(EmailMessageDto EmailMessage);
        Task<int> UpdateEmailMessage(EmailMessageDto EmailMessage);
        Task<int> DeleteEmailMessage(int Id);
        Task<EmailMessageDto> FindEmailMessageByIdAsync(int Id);
        Task<IQueryable<EmailMessageDto>> ListEmailMessageAsync();
        #endregion

        #region Financial
        Task<int> CreateFinancial(FinancialDto Financial);
        Task<int> UpdateFinancial(FinancialDto Financial);
        Task<int> DeleteFinancial(int Id);
        Task<FinancialDto> FindFinancialByIdAsync(int Id);
        Task<IQueryable<FinancialDto>> ListFinancialAsync();
        #endregion


        #region FreeEvaluationSession
        Task<int> CreateFreeEvaluationSession(FreeEvaluationSessionDto FreeEvaluationSession);
        Task<int> UpdateFreeEvaluationSession(FreeEvaluationSessionDto FreeEvaluationSession);
        Task<int> DeleteFreeEvaluationSession(int Id);
        Task<FreeEvaluationSessionDto> FindFreeEvaluationSessionByIdAsync(int Id);
        Task<IQueryable<FreeEvaluationSessionDto>> ListFreeEvaluationSessionAsync();
        #endregion



        #region MonthlyAchievements
        Task<int> CreateMonthlyAchievement(MonthlyAchievementDto MonthlyAchievements);
        Task<int> UpdateMonthlyAchievement(MonthlyAchievementDto MonthlyAchievements);
        Task<int> DeleteMonthlyAchievement(int Id);
        Task<MonthlyAchievementDto> FindMonthlyAchievementByIdAsync(int Id);
        Task<IQueryable<MonthlyAchievementDto>> ListMonthlyAchievementAsync();
        #endregion




        #region PostCategories
        Task<int> CreatePostCategory(PostCategory PostCategory);
        Task<int> UpdatePostCategory(PostCategory PostCategory);
        Task<int> DeletePostCategory(int Id);
        Task<PostCategory> FindPostCategoryByIdAsync(int Id);
        Task<IQueryable<PostCategory>> ListPostCategoryAsync();
        #endregion



        //#region Prices
        //Task<int> CreatePrice(Price Price);
        //Task<int> UpdatePrice(Price Price);
        //Task<int> DeletePrice(int Id);
        //Task<Price> FindPriceByIdAsync(int Id);
        //Task<IQueryable<Price>> ListPriceAsync();
        //#endregion



        #region SessionAttachment
        Task<int> CreateSessionAttachment(SessionAttachment SessionAttachment);
        Task<int> UpdateSessionAttachment(SessionAttachment SessionAttachment);
        Task<int> DeleteSessionAttachment(int Id);
        Task<SessionAttachment> FindSessionAttachmentByIdAsync(int Id);
        Task<IQueryable<SessionAttachment>> ListSessionAttachmentAsync();
        #endregion



        #region SessionDay
        Task<int> CreateSessionDay(SessionDay SessionDay);
        Task<int> UpdateSessionDay(SessionDay SessionDay);
        Task<int> DeleteSessionDay(int Id);
        Task<SessionDay> FindSessionDayByIdAsync(int Id);
        Task<IQueryable<SessionDay>> ListSessionDayAsync();
        #endregion




        #region Session
        Task<int> CreateSession(CalenderDto Session);
        Task<int> UpdateSession(CalenderDto Session);
        Task<int> DeleteSession(int Id);
        Task<CalenderDto> FindSessionByIdAsync(int Id);
        Task<IQueryable<CalenderDto>> ListSessionAsync();
        #endregion




        #region SliderImage
        Task<int> CreateSliderImage(SliderImage SliderImage);
        Task<int> UpdateSliderImage(SliderImage SliderImage);
        Task<int> DeleteSliderImage(int Id);
        Task<SliderImage> FindSliderImageByIdAsync(int Id);
        Task<IQueryable<SliderImage>> ListSliderImageAsync();
        #endregion






        #region StudentSchedule
        Task<int> CreateStudentSchedule(SessionDto StudentSchedule);
        Task<int> UpdateStudentSchedule(SessionDto StudentSchedule);
        Task<int> DeleteStudentSchedule(int Id);
        Task<SessionDto> FindStudentScheduleByIdAsync(int Id);
        Task<IQueryable<SessionDto>> ListStudentScheduleAsync();
        #endregion



        #region Testimonial
        Task<int> CreateTestimonial(Testmonial Testimonial);
        Task<int> UpdateTestimonial(Testmonial Testimonial);
        Task<int> DeleteTestimonial(int Id);
        Task<Testmonial> FindTestimonialByIdAsync(int Id);
        Task<IQueryable<Testmonial>> ListTestimonialAsync();
        #endregion




        #region WhatsappMessage
        Task<int> CreateWhatsappMessage(WhatsappMessageDto WhatsappMessage);
        Task<int> UpdateWhatsappMessage(WhatsappMessageDto WhatsappMessage);
        Task<int> DeleteWhatsappMessage(int Id);
        Task<WhatsappMessageDto> FindWhatsappMessageByIdAsync(int Id);
        Task<IQueryable<WhatsappMessageDto>> ListWhatsappMessageAsync();
        #endregion


        #region StudentLinks
        Task<IQueryable<StudentLink>> ListStudentLinksAsync();
        Task<int> AddStudentLink(StudentLink StudentLink);
        Task<int> RemoveLinkStudent(StudentLink StudentLink);

        #endregion
    }
}
