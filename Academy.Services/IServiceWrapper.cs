using Academy.Repository.Interface;
using Academy.Services.Calender;
using Academy.Services.City;
using Academy.Services.Course;
using Academy.Services.Currency;
using Academy.Services.Document;
using Academy.Services.Family;
using Academy.Services.Lookup;
using Academy.Services.MonthlyAchivement;
using Academy.Services.Notification;
using Academy.Services.Post;
using Academy.Services.Price;
using Academy.Services.Salary;
using Academy.Services.Session;
using Academy.Services.SiteSetting;
using Academy.Services.Student;
using Academy.Services.StudentInvoice;
using Academy.Services.Teacher;
using Academy.Services.User;

namespace Academy.Services
{
    public interface IServiceWrapper
    {
        public ITeacherService TeacherService { get; }
        public IStudentService StudentService { get; }
        public IFamilyService FamilyService { get; }
        public ICourseService CourseService { get; }
        public ICalenderService CalenderService { get; }
        public ISalaryService SalaryService { get; }
        public IStudentInvoiceService StudentInvoiceService { get; }
        public IMonthlyAchivementService MonthlyAchivementService { get; }
        public IPostService PostService { get; }
        public IPriceService PriceService { get; }
        public ISessionService SessionService { get; }

        public ICurrencyService CurrencyService { get; }

        public ICityService CityService { get; }


        public ISiteSettingService SiteSettingService { get; }

        public ILookupService LookupService { get; }
        public IUserService UserService { get; }
        public INotificationService NotificationService { get; }
        public IDocumentService DocumentService { get; }

        public IWhatsappMessageRepository WhatsappMessageRepository { get; }
        public IWhatsAppService WhatsAppService { get; }



    }
}
