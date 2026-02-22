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
using Academy.Shared;
using Microsoft.Extensions.Caching.Memory;

namespace Academy.Services
{
    public class ServiceWrapper : IServiceWrapper
    {
        private readonly IRepositoryWrapper repository;
        private readonly CommonLocalizationService localizationService;
        private readonly IMemoryCache cache;
        private readonly S3Service s3Service;

        public ServiceWrapper(IRepositoryWrapper repository, CommonLocalizationService localizationService, IMemoryCache cache, S3Service s3Service)
        {
            this.repository = repository;
            this.localizationService = localizationService;
            this.cache = cache;
            this.s3Service = s3Service;
        }

        public ITeacherService TeacherService => new TeacherService(repository, s3Service, localizationService);
        public IStudentService StudentService => new StudentService(repository, s3Service, localizationService);
        public IFamilyService FamilyService => new FamilyService(repository, s3Service, localizationService);
        public ICourseService CourseService => new CourseService(repository, s3Service);
        public ICalenderService CalenderService => new CalenderService(repository, localizationService);
        public ISalaryService SalaryService => new SalaryService(repository);
        public IStudentInvoiceService StudentInvoiceService => new StudentInvoiceService(repository);

        public IMonthlyAchivementService MonthlyAchivementService => new MonthlyAchivementService(repository);
        public IPostService PostService => new PostService(repository, s3Service);
        public IPriceService PriceService => new PriceService(repository);
        public ISessionService SessionService => new SessionService(repository);
        public ICurrencyService CurrencyService => new CurrencyService(repository);
        public ICityService CityService => new CityService(repository);
        public ISiteSettingService SiteSettingService => new SiteSettingService(repository);
        public ILookupService LookupService => new LookupService(repository, cache);
        public IUserService UserService => new UserService(repository);

        public INotificationService NotificationService => new NotificationService(repository);
        public IDocumentService DocumentService => new DocumentService(repository.DocumentRepository, repository.DocumentCategoryRepository);

        public IWhatsappMessageRepository WhatsappMessageRepository => repository.WhatsappMessageRepository;
        public IWhatsAppService WhatsAppService => new WhatsAppService(repository, new HttpClient());


    }

}
